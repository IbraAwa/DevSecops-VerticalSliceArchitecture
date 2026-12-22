using Domain.Employees;
using System.Data.Common;
using Tools.Database;

namespace Database.Infrastructure.Employees;

public interface IEmployeeRepository
{
    // Task sans <> 
    // comme un void
    public Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken);

    public Task<int> DeleteAsync(int id, CancellationToken cancellationToken);

    public Task<bool> IsExistById(int id, CancellationToken cancellationToken);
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
        // Attention méthode Async
        // mais on appel une méthode non Async
        return _connection.ExecuteNonQuery(
            "[dbo].[Employee_Create]", 
            true, 
            new { employee.Firstname, employee.Age, employee.Email});
    }

    public async Task<int> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return _connection.ExecuteNonQuery(
            "[dbo].[Employee_Delete]",
            true,
            new { id });
    }

    public async Task<bool> IsExistById(int id, CancellationToken cancellationToken) {
        Employee? employee = _connection.ExecuteReader(
            $"SELECT * FROM Employee WHERE id = @id",
            (dt) => dt.ToEmployee(),
            false,
            new { id }
            ).SingleOrDefault();

        if(employee is not null)
        {
            return true;
        }

        return false;
    }

}