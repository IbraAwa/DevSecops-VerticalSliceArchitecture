namespace Domain.Employees;

public interface IEmployeeRepository
{
    // Task sans <> 
    // comme un void
    public Task CreateAsync(Employee employee, CancellationToken cancellationToken);
}
