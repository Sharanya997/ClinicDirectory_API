using ClinicDirectory_API.Models.Clinic;
using ClinicDirectory_API.Services.Clinic.Commands;
using ClinicDirectory_API.Services.Clinic.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ClinicDirectory_API.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class ClinicController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClinicController(IMediator mediator) => _mediator = mediator;

    // ---- Reads (no auth required) ----

    [HttpGet]
    public async Task<IActionResult> GetClinics([FromQuery] GetClinicListQuery query)
        => ApiResponse(await _mediator.Send(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetClinicById(int id)
        => ApiResponse(await _mediator.Send(new GetClinicByIdQuery(id)));

    [HttpGet("open-now")]
    public async Task<IActionResult> GetOpenNow([FromQuery] string? state, [FromQuery] DateTime? at)
        => ApiResponse(await _mediator.Send(new GetOpenNowQuery(state, at)));

    [HttpPost]
    [Authorize(AuthenticationSchemes = "emas-auth")]
    public async Task<IActionResult> AddClinic([FromBody] AddClinicRequest request)
        => ApiResponse(await _mediator.Send(new AddClinicCommand(request)));

    [HttpPut("{id:int}")]
    [Authorize(AuthenticationSchemes = "emas-auth")]
    public async Task<IActionResult> UpdateClinic(int id, [FromBody] UpdateClinicRequest request)
        => ApiResponse(await _mediator.Send(new UpdateClinicCommand(id, request)));

    [HttpPatch("{id:int}/deactivate")]
    [Authorize(AuthenticationSchemes = "emas-auth")]
    public async Task<IActionResult> DeactivateClinic(int id)
        => ApiResponse(await _mediator.Send(new DeactivateClinicCommand(id)));

    [HttpPut("{id:int}/operating-hours")]
    [Authorize(AuthenticationSchemes = "emas-auth")]
    public async Task<IActionResult> ReplaceOperatingHours(int id, [FromBody] List<OperatingHourInput> hours)
       => ApiResponse(await _mediator.Send(new ReplaceOperatingHoursCommand(id, hours)));

    // ---- Shared response helper: status code comes from the envelope ----

    private IActionResult ApiResponse(ResultModel result)
    {
        var status = result.StatusCode ?? 200;
        return new ObjectResult(result) { StatusCode = status };
    }
}