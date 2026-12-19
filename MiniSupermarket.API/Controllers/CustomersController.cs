using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Customer>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await context.Customers.AsNoTracking()
            .OrderBy(customer => customer.CustomerName)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> GetById(int id, CancellationToken cancellationToken)
    {
        var customer = await context.Customers.AsNoTracking()
            .FirstOrDefaultAsync(item => item.CustomerId == id, cancellationToken);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng trong CSDL." });
        return customer;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Customer>>> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm." });

        return Ok(await context.Customers.AsNoTracking()
            .Where(customer => customer.CustomerName.Contains(keyword) || customer.PhoneNumber.Contains(keyword))
            .OrderBy(customer => customer.CustomerName)
            .ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> Create([FromBody] Customer newCustomer, CancellationToken cancellationToken)
    {
        var phoneExists = await context.Customers.AnyAsync(
            customer => customer.PhoneNumber == newCustomer.PhoneNumber, cancellationToken);
        if (phoneExists)
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống." });

        context.Customers.Add(newCustomer);
        await context.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Customer updatedCustomer, CancellationToken cancellationToken)
    {
        var customer = await context.Customers.FindAsync(new object?[] { id }, cancellationToken);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng cần sửa." });

        var phoneExists = await context.Customers.AnyAsync(
            other => other.CustomerId != id && other.PhoneNumber == updatedCustomer.PhoneNumber,
            cancellationToken);
        if (phoneExists)
            return Conflict(new { message = "Số điện thoại này đã được khách hàng khác sử dụng." });

        customer.CustomerName = updatedCustomer.CustomerName;
        customer.PhoneNumber = updatedCustomer.PhoneNumber;
        customer.Address = updatedCustomer.Address;
        customer.RewardPoints = updatedCustomer.RewardPoints;
        customer.MembershipRank = updatedCustomer.MembershipRank;
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var customer = await context.Customers.FindAsync(new object?[] { id }, cancellationToken);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng cần xóa." });

        if (await context.Orders.AnyAsync(order => order.CustomerId == id, cancellationToken))
            return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa." });

        context.Customers.Remove(customer);
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
