using AutoGen.Core;
using AutogenAgentWorkflow.Entities;

namespace AutogenAgentWorkflow.Agents
{
    public interface IAgentService
    {
         Task<IMessage> InvokeAgentOrc(TextMessageDto userInput);
        Task<List<IMessage>> PythonCodingSwarm(TextMessageDto UserMessage);
    }
}
