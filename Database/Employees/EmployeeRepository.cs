using Domain.Employees;

namespace Database.Infrastructure.Employees;

internal class EmployeeRepository : IEmployeeRepository
{
    public async Task CreateAsync(Employee employee, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
