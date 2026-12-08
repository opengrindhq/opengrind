package com.example.clinic.dto;

import java.math.BigDecimal;
import java.time.Instant;
import java.util.List;

import com.example.clinic.model.InvoiceStatus;
import com.fasterxml.jackson.annotation.JsonFormat;

import jakarta.validation.Valid;
import jakarta.validation.constraints.DecimalMin;
import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public final class InvoiceDtos {

    private InvoiceDtos() {
    }

    public record CreateInvoiceRequest(
            @NotNull Long appointmentId,
            @NotEmpty @Size(max = 20) @Valid List<LineRequest> lines,
            @Min(0) @Max(50) int discountPercent) {
    }

    public record LineRequest(
            @NotBlank @Size(max = 120) String description,
            @Min(1) @Max(100) int quantity,
            @NotNull @DecimalMin("0.00") @Digits(integer = 8, fraction = 2) BigDecimal unitPrice) {
    }

    public record LineResponse(
            String description,
            int quantity,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal unitPrice,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal amount) {
    }

    public record InvoiceResponse(
            Long id,
            String number,
            Long appointmentId,
            Long patientId,
            InvoiceStatus status,
            List<LineResponse> lines,
            int discountPercent,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal subtotal,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal discount,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal insuranceShare,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal patientDue,
            Instant issuedAt,
            Instant paidAt) {
    }
}
