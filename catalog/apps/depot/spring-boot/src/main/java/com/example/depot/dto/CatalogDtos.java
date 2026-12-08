package com.example.depot.dto;

import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Pattern;
import jakarta.validation.constraints.Size;

/** Categories, products, shelves and their stock. */
public final class CatalogDtos {

    private CatalogDtos() {
    }

    public record CategoryResponse(Long id, String name, long productCount) {
    }

    /** {@code available} is how many can still be ordered across every shelf. */
    public record ProductResponse(Long id, String sku, String name, Long categoryId, String categoryName,
            int priceCents, boolean active, long available) {
    }

    public record NewProductRequest(
            @NotBlank @Pattern(regexp = "[A-Z]{3}-[A-Z]{3}-\\d{2}", message = "must look like KIT-MUG-01") String sku,
            @NotBlank @Size(max = 120) String name,
            @NotNull Long categoryId,
            @NotNull @Min(0) @Max(10_000_000) Integer priceCents) {
    }

    public record ProductUpdateRequest(
            @NotBlank @Size(max = 120) String name,
            @NotNull Long categoryId,
            @NotNull @Min(0) @Max(10_000_000) Integer priceCents,
            @NotNull Boolean active) {
    }

    public record LocationResponse(Long id, String code, String description) {
    }

    public record StockResponse(Long id, Long productId, String sku, Long locationId, String locationCode,
            int onHand, int reserved, int available) {
    }

    /** A count correction: goods found, broken or lost. {@code delta} is added to what is on hand. */
    public record AdjustmentRequest(
            @NotNull Long productId,
            @NotNull Long locationId,
            @NotNull @Min(-10_000) @Max(10_000) Integer delta,
            @NotBlank @Size(max = 200) String reason) {
    }
}
