using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO.Invoices;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _service;

    public InvoicesController(IInvoiceService service)
    {
        _service = service;
    }

    private Guid GetUserId()
    {
        return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    // CREATE
    [HttpPost]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> Create([FromBody] CreateInvoiceDto dto)
    {
        var result = await _service.CreateInvoiceAsync(dto, GetUserId());

        return Ok(ApiResponse<InvoiceDto>
            .SuccessResponse(result, "Invoice created successfully"));
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetById(Guid id)
    {
        var result = await _service.GetInvoiceByIdByIdAsync(id, GetUserId());

        if (result == null)
            return NotFound(ApiResponse<InvoiceDto>
                .FailResponse("Invoice not found"));

        return Ok(ApiResponse<InvoiceDto>
            .SuccessResponse(result));
    }

    // GET LIST (Pagination)
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<InvoiceDto>>>> GetList([FromQuery] InvoiceFilterDto filter)
    {
        var result = await _service.GetInvoicesAsync(filter, GetUserId());

        return Ok(ApiResponse<PagedResult<InvoiceDto>>
            .SuccessResponse(result));
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<string>>> Update(Guid id, UpdateInvoiceDto dto)
    {
        var result = await _service.UpdateInvoiceAsync(id, dto, GetUserId());

        if (!result)
            return BadRequest(ApiResponse<string>
                .FailResponse("Invoice cannot be updated"));

        return Ok(ApiResponse<string>
            .SuccessResponse("Invoice updated successfully"));
    }

    // HARD DELETE
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<string>>> HardDelete(Guid id)
    {
        var result = await _service.DeleteInvoiceHardAsync(id, GetUserId());

        if (!result)
            return BadRequest(ApiResponse<string>
                .FailResponse("Invoice cannot be deleted"));

        return Ok(ApiResponse<string>
            .SuccessResponse("Invoice deleted successfully"));
    }

    // ARCHIVE (Soft Delete)
    [HttpPatch("{id}/archive")]
    public async Task<ActionResult<ApiResponse<string>>> Archive(Guid id)
    {
        var result = await _service.ArchiveInvoiceAsync(id, GetUserId());

        if (!result)
            return NotFound(ApiResponse<string>
                .FailResponse("Invoice not found"));

        return Ok(ApiResponse<string>
            .SuccessResponse("Invoice archived successfully"));
    }

    // CHANGE STATUS
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ApiResponse<string>>> ChangeStatus(Guid id, ChangeInvoiceStatusDto dto)
    {
        if (!Enum.TryParse<InvoiceStatus>(dto.Status, true, out var status))
            return BadRequest(ApiResponse<string>
                .FailResponse("Invalid invoice status"));

        var result = await _service.ChangeInvoiceStatusAsync(id, status, GetUserId());

        if (!result)
            return NotFound(ApiResponse<string>
                .FailResponse("Invoice not found"));

        return Ok(ApiResponse<string>
            .SuccessResponse("Invoice status updated successfully"));
    }
}