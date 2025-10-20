namespace AutogenAgentWorkflow.Entities
{
    public class SwarmResponseDto
    {
        public bool Success { get; set; }
        public int MessageCount { get; set; }
        public List<MessageDto> Messages { get; set; } = new();
        public DateTime Timestamp { get; set; }
    }

}
