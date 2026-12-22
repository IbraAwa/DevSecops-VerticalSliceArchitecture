using Database.Infrastructure.Employees;

namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Delete;


public interface IDeleteEmployeeHandler
{
    public Task ExecuteAsync(DeleteEmployeeRequest request, CancellationToken cancellationToken);
}

public class DeleteEmployeeHandler : IDeleteEmployeeHandler
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDeleteEmployeeValidator _validator;

    public DeleteEmployeeHandler(IEmployeeRepository employeeRepository, IDeleteEmployeeValidator validator)
    {
        _employeeRepository = employeeRepository;
        _validator = validator;
    }

    public async Task ExecuteAsync(DeleteEmployeeRequest request, CancellationToken cancellationToken)
    {
        
        if(!await _validator.IsExist(request.Id, cancellationToken))
        {
            throw new Exception("Ce que vous essayer de supprimer n'existe pas");
        }

        if(!_validator.IsValidNumber(request.Id))
        {
            throw new Exception("L'id est invalide");
        }

        int rowsCount = await _employeeRepository.DeleteAsync(request.Id, cancellationToken);

        if(rowsCount is not 1)
        {
            throw new Exception("Pendant la suprresion 0 ou plusieurs lignes ont été supprimé");
        }
    }
}
