package com.example.depot.dto;

import java.time.Instant;
import java.util.List;

import com.example.depot.model.OrderStatus;

import jakarta.validation.Valid;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public final class OrderDtos {

    private OrderDtos() {
    }

    public record CheckoutRequest(
            @NotEmpty @Size(max = 20) List<@Valid @NotNull LineRequest> lines,
            @NotNull @Valid ShipTo shipTo) {
    }

    public record LineRequest(
            @NotNull Long productId,
            @NotNull @Min(1) @Max(99) Integer quantity) {
    }

    public record ShipTo(
            @NotBlank @Size(max = 100) String name,
            @NotBlank @Size(max = 120) String line1,
            @NotBlank @Size(max = 80) String city,
            @NotBlank @Size(max = 16) String postalCode) {
    }

    public record PayRequest(@NotBlank @Size(max = 64) String paymentReference) {
    }

    public record ShipRequest(
            @NotBlank @Size(max = 40) String carrier,
            @NotBlank @Size(max = 64) String trackingCode) {
    }

    public record LineResponse(Long id, Long productId, String sku, String name, int quantity, int unitPriceCents,
            int lineTotalCents) {
    }

    public record OrderResponse(Long id, String number, OrderStatus status, Long customerId, String customerName,
            Instant placedAt, Instant reservedUntil, Instant paidAt, Instant cancelledAt, Instant pickedAt,
            Instant shippedAt, String carrier, String trackingCode, ShipTo shipTo, List<LineResponse> lines,
            int subtotalCents, int shippingCents, int totalCents) {
    }

    public record SummaryLine(String sku, int quantity) {
    }

    /** An order in a list: enough to tell orders apart and to see what is in each. */
    public record OrderSummary(Long id, String number, OrderStatus status, String customerName, Instant placedAt,
            int itemCount, int totalCents, List<SummaryLine> lines) {
    }

    public record Pick(Long lineId, String sku, String name, String locationCode, int quantity) {
    }

    /** What a picker takes from which shelf for one paid order. */
    public record PickTicket(Long orderId, String number, String customerName, Instant paidAt, List<Pick> picks) {
    }
}
