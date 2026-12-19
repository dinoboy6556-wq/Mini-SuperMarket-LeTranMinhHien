using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Warehouse")]
public class ProductsController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await context.Products.AsNoTracking()
            .Include(product => product.Category)
            .OrderBy(product => product.ProductName)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await context.Products.AsNoTracking()
            .Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.ProductId == id, cancellationToken);
        if (product is null)
            return NotFound(new { message = "Không tìm thấy sản phẩm." });
        return product;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Product>>> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Nhập tên hoặc mã vạch sản phẩm để tìm kiếm." });

        return Ok(await context.Products.AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.ProductName.Contains(keyword) || product.Barcode.Contains(keyword))
            .OrderBy(product => product.ProductName)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<List<Product>>> GetLowStock(CancellationToken cancellationToken)
    {
        return Ok(await context.Products.AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.StockQuantity <= product.MinStockQuantity)
            .OrderBy(product => product.StockQuantity)
            .ToListAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] Product newProduct, CancellationToken cancellationToken)
    {
        if (!await context.Categories.AnyAsync(category => category.CategoryId == newProduct.CategoryId, cancellationToken))
            return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại." });

        if (await context.Products.AnyAsync(product => product.Barcode == newProduct.Barcode, cancellationToken))
            return Conflict(new { message = "Mã vạch đã tồn tại." });

        context.Products.Add(newProduct);
        await context.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product updatedProduct, CancellationToken cancellationToken)
    {
        var product = await context.Products.FindAsync(new object?[] { id }, cancellationToken);
        if (product is null)
            return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật." });

        if (!await context.Categories.AnyAsync(category => category.CategoryId == updatedProduct.CategoryId, cancellationToken))
            return BadRequest(new { message = "Nhóm hàng được chọn không tồn tại." });

        if (await context.Products.AnyAsync(item => item.ProductId != id && item.Barcode == updatedProduct.Barcode, cancellationToken))
            return Conflict(new { message = "Mã vạch đã được sản phẩm khác sử dụng." });

        product.Barcode = updatedProduct.Barcode;
        product.ProductName = updatedProduct.ProductName;
        product.Price = updatedProduct.Price;
        product.CostPrice = updatedProduct.CostPrice;
        product.StockQuantity = updatedProduct.StockQuantity;
        product.MinStockQuantity = updatedProduct.MinStockQuantity;
        product.Unit = updatedProduct.Unit;
        product.BestBeforeDate = updatedProduct.BestBeforeDate;
        product.CategoryId = updatedProduct.CategoryId;
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await context.Products.FindAsync(new object?[] { id }, cancellationToken);
        if (product is null)
            return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa." });

        if (await context.OrderDetails.AnyAsync(detail => detail.ProductId == id, cancellationToken))
            return Conflict(new { message = "Sản phẩm đã xuất hiện trong hóa đơn, không thể xóa." });

        context.Products.Remove(product);
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
