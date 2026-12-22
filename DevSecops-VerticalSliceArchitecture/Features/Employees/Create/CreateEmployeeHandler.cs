using Database.Infrastructure.Employees;
using Domain.Employees;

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
    private readonly IEmployeeRepository _employeeRepository;

    public CreateEmployeeHandler(
        ICreateEmployeeValidator validator, 
        IEmployeeRepository employeeRepository)
    {
        _validator = validator;
        _employeeRepository = employeeRepository;
    }

    public async Task<CreateEmployeeResponse> ExecuteAsync(CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        bool allValid = await _validator.IsValid(request, cancellationToken);
        if(!allValid)
        {
            throw new Exception("le validator n'est pas passé");
        }

        Employee newEmployee = Employee.Create(request.Firstname, request.Age, request.Email);
        int rowsCount = await _employeeRepository.CreateAsync(newEmployee, cancellationToken);

        if(rowsCount is not 1)
        {
            throw new Exception("Aucune ligne rajouté ou trop de ligne rajouté");
        }

        return new CreateEmployeeResponse(newEmployee.Email);
    }
}
