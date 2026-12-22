namespace Domain.Employees;

public class Employee
{
    public Employee(int id, string firstname, int age, string email)
    {
        Id = id;
        Firstname = firstname;
        Age = age;
        Email = email;
    }

    private Employee(string firstname, int age, string email)
    {
        Firstname = firstname;
        Age = age;
        Email = email;
    }

    public int Id { get; set; }
    
    public string Firstname { get; set; }

    public int Age { get; set; }

    public string Email { get; set; }


    // passer par une méthode create
    // au lieu du constructeur
    // permet de rajouter des régles métier si besoin à l'avenir
    public static Employee Create(string firstname, int age, string email)
    {
        return new Employee(firstname, age, email);
    }
}
