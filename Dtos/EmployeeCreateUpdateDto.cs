using System.ComponentModel.DataAnnotations;

namespace AppApi.Dtos;

public class EmployeeCreateUpdateDto
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }
    [MaxLength(200)] public string? AddressLine1 { get; set; }
    [MaxLength(200)] public string? AddressLine2 { get; set; }
    [MaxLength(100)] public string? Suburb { get; set; }
    [MaxLength(4)] public string? Postcode { get; set; }
    [MaxLength(3)] public string? State { get; set; }
}