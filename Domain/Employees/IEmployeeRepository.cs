namespace Domain.Employees;

public interface IEmployeeRepository
{
    // Task sans <> 
    // comme un void
    public Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken);

    public Task<int> DeleteAsync(int id, CancellationToken cancellationToken);

    public Task<bool> IsExistById(int id, CancellationToken cancellationToken);
}
