using ASP.NET_imtahan_Project.Common;
using ASP.NET_imtahan_Project.DTO;
using ASP.NET_imtahan_Project.Models;
using ASP.NET_imtahan_Project.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_imtahan_Project.Controller;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> CreateInvoice([FromBody] CreateInvoiceDto dto)
    {
        var result = await _invoiceService.CreateInvoiceAsync(dto);
        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(result, "Invoice created successfully"));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoiceById(Guid id)
    {
        var result = await _invoiceService.GetInvoiceByIdByIdAsync(id);
        if (result == null)
            return NotFound(new ApiResponse<InvoiceDto> { Success = false, Message = "Invoice not found" });

        return Ok(ApiResponse<InvoiceDto>.SuccessResponse(result));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<InvoiceDto>>>>
     GetInvoices([FromQuery] int page = 1,
                 [FromQuery] int pageSize = 10)
    {
        var result = await _invoiceService.GetInvoicesAsync(page, pageSize);

        return Ok(ApiResponse<PagedResult<InvoiceDto>>
            .SuccessResponse(result));
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvoice(Guid id, [FromBody] UpdateInvoiceDto dto)
    {
        var success = await _invoiceService.UpdateInvoiceAsync(id, dto);
        if (!success)
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Cannot update invoice" });

        return Ok();
    }

    [HttpDelete("{id}/hard")]
    public async Task<IActionResult> DeleteInvoice(Guid id)
    {
        var success = await _invoiceService.DeleteInvoiceHardAsync(id);
        if (!success)
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Cannot delete invoice" });

        return NoContent();
    }

    [HttpDelete("{id}/soft")]
    public async Task<IActionResult> ArchiveInvoice(Guid id)
    {
        var success = await _invoiceService.ArchiveInvoiceAsync(id);
        if (!success)
            return NotFound(new ApiResponse<object> { Success = false, Message = "Invoice not found" });

        return NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeInvoiceStatus(Guid id, [FromQuery] InvoiceStatus status)
    {
        var success = await _invoiceService.ChangeInvoiceStatusAsync(id, status);
        if (!success)
            return NotFound(new ApiResponse<object> { Success = false, Message = "Invoice not found" });

        return NoContent();
    }
}
