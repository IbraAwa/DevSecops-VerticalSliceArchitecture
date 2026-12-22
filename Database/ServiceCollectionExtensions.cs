using System.Data.Common;
using Database.Infrastructure.Employees;
using Domain.Employees;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace Database.Infrastructure;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddDatabaseInfrastructure(string connectionString)
        {
            // Une connexion par requête HTTP : ouverte une seule fois ici,
            // partagée par tous les repositories, fermée (Dispose) par le conteneur en fin de requête
            services.AddScoped<DbConnection>(_ =>
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                return connection;
            });

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            return services;
        }
    }
}
