namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Create;


// Reponse :
// c'est le DTO renvoyé par l'api VERS le consommateur/navigateur
public record CreateEmployeeResponse(int id, string email);