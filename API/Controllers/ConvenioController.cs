using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConvenioController : ControllerBase
{
    private readonly IConvenioService _service;

    public ConvenioController(IConvenioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _service.GetAllConvenios(cancellationToken);
        return Ok(result);
    }
}