using Grpc.Core;

namespace AutogenAgentWorkflow.Entities
{
    public class TextMessageDto
    {

        public string? Role { get; set ; }
        public string? Content { get; set; }

        public string? Provider {  get; set; }

    }
}
