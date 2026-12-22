using Domain.Employees;
using System.Data.Common;
using Tools.Database;

namespace Database.Infrastructure.Employees;

internal class EmployeeRepository : IEmployeeRepository
{
    private readonly DbConnection _connection;

    public EmployeeRepository(DbConnection connection)
    {
        _connection = connection;
    }

    public async Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken)
    {
        // Attention méthode Async
        // mais on appel une méthode non Async
        return await _connection.ExecuteNonQueryAsync(
            "[dbo].[Employee_Create]", 
            true, 
            new { employee.Firstname, employee.Age, employee.Email});
    }

    public async Task<int> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return await _connection.ExecuteNonQueryAsync(
            "[dbo].[Employee_Delete]",
            true,
            new { id });
    }

    public async Task<bool> IsExistById(int id, CancellationToken cancellationToken) {
        Employee? employee = await _connection.ExecuteReaderAsync(
            $"SELECT * FROM Employee WHERE id = @id",
            (dt) => dt.ToEmployee(),
            false,
            new { id }
            ).SingleOrDefaultAsync();

        if(employee is not null)
        {
            return true;
        }

        return false;
    }

}