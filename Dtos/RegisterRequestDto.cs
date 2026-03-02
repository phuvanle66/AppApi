using System.ComponentModel.DataAnnotations;

namespace AppApi.Dtos;

public class RegisterRequestDto
{
    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [EmailAddress, MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(50)]
    public string? FullName { get; set; }
}