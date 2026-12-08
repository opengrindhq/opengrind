package com.example.depot.dto;

import java.time.Instant;
import java.util.List;

import com.example.depot.model.ReturnRequest;

import jakarta.validation.Valid;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public final class ReturnDtos {

    private ReturnDtos() {
    }

    /** {@code lineId} is the order line's id. */
    public record NewReturnRequest(
            @NotNull Long orderId,
            @NotBlank @Size(max = 200) String reason,
            @NotEmpty @Size(max = 20) List<@Valid @NotNull ReturnLineRequest> lines) {
    }

    public record ReturnLineRequest(@NotNull Long lineId, @NotNull @Min(1) Integer quantity) {
    }

    /** What the warehouse found in the parcel. A line left out is taken as resellable. */
    public record ReceiveRequest(@Size(max = 20) List<@Valid @NotNull Inspection> lines) {
    }

    public record Inspection(@NotNull Long lineId, @NotNull Boolean resellable) {
    }

    public record RejectRequest(@NotBlank @Size(max = 200) String note) {
    }

    public record ReturnLineResponse(Long lineId, String sku, int quantity, int unitPriceCents, Boolean resellable) {
    }

    public record ReturnResponse(Long id, Long orderId, String orderNumber, ReturnRequest.Status status,
            String reason, Instant requestedAt, Instant closedAt, String note, Integer refundCents,
            List<ReturnLineResponse> lines) {
    }

    public record ReturnSummary(Long id, Long orderId, String orderNumber, ReturnRequest.Status status,
            String reason, Instant requestedAt, Integer refundCents) {
    }
}
