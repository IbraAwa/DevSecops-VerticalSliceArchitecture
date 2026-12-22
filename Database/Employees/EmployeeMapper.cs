using Domain.Employees;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Database.Infrastructure.Employees;

// le mapper est au niveau de l'infra
// car on mapp d'un reader (une classe d'un appel DB) à une propriété C#
public static class EmployeeMapper
{
    extension(IDataRecord record)
    {
        public Employee ToEmployee()
        {
            return new Employee(
                (int)record["Id"],
                (string)record["Firstname"],
                (int)record["Age"],
                (string)record["Email"]
             );
        }
    }
}
