using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using para.DTOs;
using para.Services;

namespace para.Controllers.Api;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/products")]
public class ProductsController(IService<ProductDTO, CreateProductDTO, UpdateProductDTO, PatchProductDTO> service)
    : CrudController<ProductDTO, CreateProductDTO, UpdateProductDTO, PatchProductDTO>(service)
{
    [AllowAnonymous]
    [MapToApiVersion("1.0")]
    public override Task<ActionResult<List<ProductDTO>>> GetAll([Range(1, int.MaxValue)] int page = 1,
        [Range(1, 100)] int pageSize = 10, CancellationToken ct = default) =>
        base.GetAll(page, pageSize, ct);

    [HttpGet]
    [AllowAnonymous]
    [MapToApiVersion("2.0")]
    [ProducesResponseType<ProductCatalogV2DTO>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductCatalogV2DTO>> GetAllV2([Range(1, int.MaxValue)] int page = 1,
        [Range(1, 100)] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await GetPageAsync(page, pageSize, ct);

        var items = result.Items.Select(item => new ProductCatalogItemV2DTO(
            new(item.Id, item.ProductName, item.Description, item.ImagePath, item.Category),
            new(item.Price, "RUB"),
            new(item.StockQuantity > 0, item.StockQuantity))).ToArray();

        return Ok(new ProductCatalogV2DTO(items, result.TotalCount, page, pageSize));
    }

    [AllowAnonymous]
    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<ActionResult<ProductDTO>> GetById(int id, CancellationToken ct = default) =>
        base.GetById(id, ct);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<ActionResult<ProductDTO>> Create(CreateProductDTO dto, CancellationToken ct = default) =>
        base.Create(dto, ct);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Update(int id, UpdateProductDTO dto, CancellationToken ct = default) =>
        base.Update(id, dto, ct);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Patch(int id, PatchProductDTO dto, CancellationToken ct = default) =>
        base.Patch(id, dto, ct);

    [MapToApiVersion("1.0")]
    [MapToApiVersion("2.0")]
    public override Task<IActionResult> Delete(int id, CancellationToken ct = default) =>
        base.Delete(id, ct);

    protected override object GetCreatedRouteValues(int id) =>
        new Dictionary<string, object?> { ["id"] = id, ["api-version"] = HttpContext.GetRequestedApiVersion()?.ToString() };
}
