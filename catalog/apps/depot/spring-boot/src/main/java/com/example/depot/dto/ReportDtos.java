package com.example.depot.dto;

import java.time.LocalDate;

public final class ReportDtos {

    private ReportDtos() {
    }

    /** Orders paid and money refunded between two days, both included. */
    public record SalesReport(LocalDate from, LocalDate to, long orders, long revenueCents, long refundsCents,
            long netCents) {
    }

    public record LowStockItem(Long productId, String sku, String name, long available) {
    }

    public record ReleaseResult(int released) {
    }
}
