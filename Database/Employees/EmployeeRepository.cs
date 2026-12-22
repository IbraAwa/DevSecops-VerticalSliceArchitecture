using Domain.Employees;
using System.Data.Common;
using Tools.Database;

namespace Database.Infrastructure.Employees;

public interface IEmployeeRepository
{
    // Task sans <> 
    // comme un void
    public Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken);
}


internal class EmployeeRepository : IEmployeeRepository
{
    private readonly DbConnection _connection;

    public EmployeeRepository(DbConnection connection)
    {
        _connection = connection;
    }

    public async Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken)
    {
        return _connection.ExecuteNonQuery(
            "[dbo].[Employee_Create]", 
            true, 
            new { employee.Firstname, employee.Age, employee.Email});
    }
}