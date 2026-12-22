using Microsoft.AspNetCore.Mvc;

namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Create;

// le endpoint
// est ma porte d'entrée vers ma sous feature
// feature étant employee
// sous feature étant soit
// C : Create
// R : Read
// U : Update
// D : Delete

[ApiController]
[Route(EmployeeRoute.Route)]
public class CreateEmployeeEndpoint : ControllerBase
{
    private readonly ICreateEmployeeHandler _handler;

    public CreateEmployeeEndpoint(ICreateEmployeeHandler handler)
    {
        _handler = handler;
    }

    [HttpPost]
    [ProducesResponseType<CreateEmployeeResponse>(201)]
    public async Task<ActionResult<CreateEmployeeResponse>> Create(
        CreateEmployeeRequest request, 
        CancellationToken cancellationToken)
    {
        try
        {
            CreateEmployeeResponse response = await _handler.ExecuteAsync(request, cancellationToken);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
