using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Warehouse")]
public class CategoriesController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Category>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await context.Categories.AsNoTracking()
            .OrderBy(category => category.CategoryName)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> GetById(int id, CancellationToken cancellationToken)
    {
        var category = await context.Categories.AsNoTracking()
            .FirstOrDefaultAsync(item => item.CategoryId == id, cancellationToken);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng trong CSDL." });
        return Ok(category);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Category>>> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });

        return Ok(await context.Categories.AsNoTracking()
            .Where(category => category.CategoryName.Contains(keyword))
            .OrderBy(category => category.CategoryName)
            .ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create([FromBody] Category newCategory, CancellationToken cancellationToken)
    {
        context.Categories.Add(newCategory);
        await context.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category updatedCategory, CancellationToken cancellationToken)
    {
        var category = await context.Categories.FindAsync(new object?[] { id }, cancellationToken);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa." });

        category.CategoryName = updatedCategory.CategoryName;
        category.Description = updatedCategory.Description;
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = await context.Categories.FindAsync(new object?[] { id }, cancellationToken);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa." });

        if (await context.Products.AnyAsync(product => product.CategoryId == id, cancellationToken))
            return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm. Hãy chuyển sản phẩm sang nhóm khác trước." });

        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin Nutri Mart." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Quầy thu ngân Nutri Mart sẵn sàng." });
}
