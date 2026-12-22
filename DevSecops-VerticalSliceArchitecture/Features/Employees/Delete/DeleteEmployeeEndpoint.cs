using Microsoft.AspNetCore.Mvc;

namespace DevSecops_VerticalSliceArchitecture.Features.Employees.Delete;


[ApiController]
[Route(EmployeeRoute.Route)]
public class DeleteEmployeeEndpoint : ControllerBase
{
	private readonly IDeleteEmployeeHandler _deleteEmployeeHandler;

    public DeleteEmployeeEndpoint(IDeleteEmployeeHandler deleteEmployeeHandler)
    {
        _deleteEmployeeHandler = deleteEmployeeHandler;
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(DeleteEmployeeRequest request, CancellationToken cancellationToken)
    {
		try
		{
            await _deleteEmployeeHandler.ExecuteAsync(request, cancellationToken);

            return NoContent();
        }
		catch (Exception ex)
		{
            // pourquoi un object lambda
            // ainsi le bad request renvoie un json et non un text
            // sans new { ex.Message } => erreur de validité
            // avec new { ex.Message } => " "Message": erreur de validité "
            return BadRequest(new { ex.Message });
		}
    }
}
