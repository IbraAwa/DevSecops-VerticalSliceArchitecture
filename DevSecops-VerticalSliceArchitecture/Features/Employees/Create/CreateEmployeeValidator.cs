namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Create;


// il a pour role de valider les donnée
// il connait la base de donnée
// et va utilisé la base  de donnée pour savoir si tout est valide

// exemple :
// chaque email est unique
// le validator va recevoir l'email ensuite regarder dans la base de donnée
// si l'email existe déjà
// et si l'email existe déjà il va refuser sinon il va accepter

public interface ICreateEmployeeValidator
{
    public Task<bool> IsValid(CreateEmployeeRequest request, CancellationToken cancellationToken);
}

public class CreateEmployeeValidator : ICreateEmployeeValidator
{
    public async Task<bool> IsValid(CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
