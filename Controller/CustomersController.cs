using ASP.NET_imtahan_Project.DTO;
using ASP.NET_imtahan_Project.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ASP.NET_imtahan_Project.Common;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> AddCustomer([FromBody] CreateCustomerDto dto)
    {
        var result = await _customerService.AddCustomerAsync(dto);
        return Ok(ApiResponse<CustomerDto>.SuccessResponse(result, "Customer created successfully"));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetCustomers(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _customerService.GetCustomersAsync(page, pageSize);

        return Ok(ApiResponse<PagedResult<CustomerDto>>
            .SuccessResponse(result));
    }



    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> GetCustomerById(Guid id)
    {
        var result = await _customerService.GetCustomerByIdByIdAsync(id);
        if (result == null)
            return NotFound(new ApiResponse<CustomerDto> { Success = false, Message = "Customer not found" });

        return Ok(ApiResponse<CustomerDto>.SuccessResponse(result));
    }

    

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<CustomerDto>>> UpdateCustomer(
    Guid id,
    [FromBody] UpdateCustomerDto dto)
    {
        var success = await _customerService.UpdateCustomerAsync(id, dto);

        if (success is null)
            return NotFound(new ApiResponse<CustomerDto>
            {
                Success = false,
                Message = "Customer not found",
                Data = default
            });

        return Ok(ApiResponse<CustomerDto>.SuccessResponse(
            success,
            "Customer updated successfully"
        ));
    }


    [HttpDelete("{id}/hard")]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        var success = await _customerService.DeleteCustomerHardAsync(id);
        if (!success) return BadRequest(new ApiResponse<object> { Success = false, Message = "Cannot delete customer" });
        return NoContent();
    }

    [HttpDelete("{id}/soft")]
    public async Task<IActionResult> ArchiveCustomer(Guid id)
    {
        var success = await _customerService.ArchiveCustomerAsync(id);
        if (!success) return NotFound(new ApiResponse<object> { Success = false, Message = "Customer not found" });
        return NoContent();
    }
}
