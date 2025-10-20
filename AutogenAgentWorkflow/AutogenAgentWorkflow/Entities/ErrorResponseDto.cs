namespace AutogenAgentWorkflow.Entities
{
    public class ErrorResponseDto
    {
        public string Error { get; set; } = string.Empty;
        public List<string> Details { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
