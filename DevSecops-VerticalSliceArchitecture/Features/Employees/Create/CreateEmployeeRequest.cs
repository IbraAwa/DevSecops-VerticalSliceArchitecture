using System.ComponentModel.DataAnnotations;

namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Create;

// Request 
// c'est les appels de l'extérieur vers l'api
// c'est les requête reçu par l'api
public record CreateEmployeeRequest
(
    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    string Firstname,

    [Required]
    [EmailAddress]
    [MinLength(1)]
    [MaxLength(355)]
    string Email,

    [Required]
    [Range(16, 120)]
    int Age
);
