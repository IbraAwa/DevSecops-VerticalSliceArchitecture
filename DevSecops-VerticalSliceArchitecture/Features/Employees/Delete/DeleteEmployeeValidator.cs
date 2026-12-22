using Database.Infrastructure.Employees;

namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Delete;

public interface IDeleteEmployeeValidator
{
    public Task<bool> IsExist(int id, CancellationToken cancellationToken);

    public bool IsValidNumber(int id);
}
public class DeleteEmployeeValidator : IDeleteEmployeeValidator
{
    private readonly IEmployeeRepository _repository;

    public DeleteEmployeeValidator(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    // je le montre uniquement
    // pour le coté académique
    // et vous montrer qu'un validator
    // au dela de valider comme dans un DTO
    // il est capable de lire dans la DB
    // et selon les info récupérer dans la DB
    // dire oui ou non si cela existe ou si c'est valide

    // méthode asynchrone car on va appeler une méthode asynchrone
    public async Task<bool> IsExist(int id, CancellationToken cancellationToken)
    {
        bool isExist = await _repository.IsExistById(id, cancellationToken);

        if (!isExist) return false;

        return true;
    }

    // méthode non async
    // car on n'appel pas de méthode asynchrone et on reste a notre application
    public bool IsValidNumber(int id)
    {
       if(id <= 0 || id > int.MaxValue) return false;

        return true;
    }
}
