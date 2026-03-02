namespace AppApi.Dtos;

public class AiChatResponseDto
{
    public string Answer { get; set; } = string.Empty;
    public List<string>? ToolsCalled { get; set; }
    public string SessionId { get; set; } = string.Empty;
}