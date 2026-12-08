namespace para.DTOs;

public sealed record ProductCatalogV2DTO(IReadOnlyList<ProductCatalogItemV2DTO> Items, int Total, int Page, int PageSize);

public sealed record ProductCatalogItemV2DTO(ProductDetailsV2DTO Product, ProductPricingV2DTO Pricing,
    ProductAvailabilityV2DTO Availability);

public sealed record ProductDetailsV2DTO(int Id, string Name, string? Description, string? ImagePath,
    CategorySummaryDTO Category);

public sealed record ProductPricingV2DTO(decimal Value, string Currency);

public sealed record ProductAvailabilityV2DTO(bool InStock, int Quantity);
