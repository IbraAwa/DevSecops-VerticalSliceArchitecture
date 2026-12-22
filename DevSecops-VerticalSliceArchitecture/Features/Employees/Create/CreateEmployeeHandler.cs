namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Create;


// le Handler
// à un role d'orchestrateur
/// <summary>
// c'est à dire qu'il va lui décider quel méthode appeler a quel moment
// pour pouvoir aboutir à notre fonctionnalité
/// </summary>

public interface ICreateEmployeeHandler
{
    public Task<CreateEmployeeResponse> ExecuteAsync(
        CreateEmployeeRequest request, 
        CancellationToken cancellationToken);
}


public class CreateEmployeeHandler : ICreateEmployeeHandler
{
    private readonly ICreateEmployeeValidator _validator;

    public CreateEmployeeHandler(ICreateEmployeeValidator validator)
    {
        _validator = validator;
    }

    public async Task<CreateEmployeeResponse> ExecuteAsync(CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
