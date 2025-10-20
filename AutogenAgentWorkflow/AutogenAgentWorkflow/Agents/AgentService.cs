using Google.Cloud.AIPlatform.V1;
using Microsoft.Extensions.ObjectPool;
using System.Collections.Specialized;
using System.Text;
using AutoGen.Core;
using AutoGen.Gemini;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using OpenAI.Chat;
using AutogenAgentWorkflow.Entities;
using Microsoft.SemanticKernel.Agents;
using Microsoft.Extensions.Options;


namespace AutogenAgentWorkflow.Agents
{

    
    public class AgentService:IAgentService
    {
        private readonly IConfiguration _configuration;
        public AgentService(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        public async Task<IMessage> InvokeAgentOrc(TextMessageDto userInput)
        {
            var key = _configuration["GEMINI_API_KEY"];

            IMessage reply = new TextMessage(Role.Assistant, string.Empty);

            if (string.IsNullOrWhiteSpace(key))
            {
                return reply;
            }
       

            var geminiAgent = new GeminiChatAgent(
                                                   name: "gemini",
                                                   model: "gemini-2.0-flash",
                                                   apiKey: key,
                                                   systemMessage: "You are a helpful C# engineer, put your code between ```csharp and ```, don't explain the code")
                                                   .RegisterMessageConnector()
                                                   .RegisterPrintMessage();
            if (userInput != null && !string.IsNullOrWhiteSpace(userInput.Content))
            {
                reply = await geminiAgent.SendAsync(userInput.Content.ToString());
            
            }

            return reply;
        }

        public async Task<List<IMessage>> PythonCodingSwarm(TextMessageDto UserMessage)
        {
            var key = _configuration["GEMINI_API_KEY"];
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("GEMINI_API_KEY is not configured");
            }

            if (string.IsNullOrWhiteSpace(UserMessage.Content))
            {
                throw new ArgumentException("User message content cannot be null or empty", nameof(UserMessage));
            }

            List<IMessage> replies = new List<IMessage>();

            try
            {
                var admin = new GeminiChatAgent(
                    name: "admin",
                    model: "gemini-2.0-flash",
                    apiKey: key,
                    systemMessage:"Your task is to manage the agents to complete a given task." +
                                  "Use planner agent only once in the beginning to create the architecture of the project."+
                                  "Use all agents to rationally step by step based on the task."+
                                  "Do not ever provide any response."
                    
                            )
                    .RegisterMessageConnector()
                    .RegisterPrintMessage();

                var planner = new GeminiChatAgent(
                    name: "planner",
                    model: "gemini-2.0-flash",
                    apiKey: key,
                    systemMessage: "You are an Senior Architect. Create a plan according to the user request. " +
                                  "Intially come up with the project architecture in a mermaid graph TD format. " +
                                  "Ask the coder agent to implement the modules one by one based on the architecture." +
                                  "Do not add python code in response only mention the file name and implementations needed."+
                                  "Output should be in following format:\r\nfile names,file descriptions,mermaid architecture")
                    .RegisterMessageConnector()
                    .RegisterPrintMessage();

                var coder = new GeminiChatAgent(
                    name: "coder",
                    model: "gemini-2.0-flash",
                    apiKey: key,
                    systemMessage: "You are a helpful python developer who always writes code based on the plan from planner agent " +
                                  "Implement all files from plan at one go based on the architecture given by planner agent."+
                                  "Put your code between ```python and ``` along with file name in header like - ##main.py based on planner agent given file names. " +
                                  "Example output: file name in header like - ##main.py\r\n```python\r\n#python code\r\n``` ##view.py ```python\r\n#python code\r\n```"+            
                                  "Don't explain the code unless asked.")
                    .RegisterMessageConnector()
                    .RegisterPrintMessage();

                var reviewer = new GeminiChatAgent(
                    name: "reviewer",
                    model: "gemini-2.0-flash",
                    apiKey: key,
                    systemMessage: "You are a Senior python developer who reviews the code from coder agent." +
                                  "Inspect the code generated by the Coder Agent."+
                                  "Identify logical, structural and syntactical problems."+
                                  "Suggest concise, actionable improvements."+
                                  "Do not provide any code in response , coding tasks will be performed by coder agent" +
                                  "Output your review in the following format:\r\nReview Summary, Strengths, Weaknesses, Suggested Fixes, and Overall Verdict (Pass / Needs Revision)."

                                  )
                    .RegisterMessageConnector()
                    .RegisterPrintMessage();

                var tester  = new GeminiChatAgent(
                    name: "tester",
                    model: "gemini-2.0-flash",
                    apiKey: key,
                    systemMessage: "You are a Senior python tester who writes test cases to test the code from coder agent." +
                                  "Write unit tests and integration tests to test the code."+
                                  "Output the test cases in the following format:\r\nPut your code between ```python and ``` along with file name in header like - ##test_main.py")
                    .RegisterMessageConnector()
                    .RegisterPrintMessage();
                    
                var finalapprover   = new GeminiChatAgent(
                    name: "finalapprover",
                    model: "gemini-2.0-flash",
                    apiKey: key,
                    systemMessage: "You are a project manager who approves the final code from coder agent with all the files defined by planner agent." +
                                  "Review all reports: Planner summary, Reviewer feedback and Tester test Cases" +
                                  "Do not provide any code in response , coding tasks will be performed by coder and tester agent"+
                                  "Judge whether the final project meets all functional, quality, and architectural standards."+
                                  "Give a verdict: 'APPROVED', 'REVISE', or 'REJECTED'.")
                     .RegisterMessageConnector()
                     .RegisterPrintMessage();


                var groupChat = new GroupChat(
                    admin: admin,
                    members: [planner, coder , reviewer , tester , finalapprover]
             );

                // Create the task message
                var taskMessage = new TextMessage(Role.User, UserMessage.Content,"user");

                // Add initial message to replies
                replies.Add(taskMessage);

                // Use GroupChat.SendAsync directly with maxRound 
                await foreach (var message in groupChat.SendAsync(replies, maxRound: 15))
                {
                    replies.Add(message);

                    // Optional: Add termination condition
                    // For example, terminate when coder says "TERMINATE" or task is complete
                    if (message.GetContent()?.Contains("APPROVED", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        break;
                    }
                }

                return replies;

            }
            catch (Exception ex)
            {
                // Log the exception (use your logging framework)
                // _logger.LogError(ex, "Error in PythonCodingSwarm");

                // Return error message
                replies.Add(new TextMessage(
                    role: Role.Assistant,
                    content: $"An error occurred: {ex.Message}",
                    from: "system"));

                return replies;
            }
        }
    }
}
