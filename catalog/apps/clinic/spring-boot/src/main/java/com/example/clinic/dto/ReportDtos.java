package com.example.clinic.dto;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.util.List;

import com.fasterxml.jackson.annotation.JsonFormat;

public final class ReportDtos {

    private ReportDtos() {
    }

    public record DailyReport(LocalDate date, long booked, long completed, long noShows, long cancelled) {
    }

    public record DoctorMissed(Long doctorId, String doctorName, long noShows, long lateCancellations, long missed) {
    }

    public record MissedReport(LocalDate from, LocalDate to, List<DoctorMissed> doctors) {
    }

    public record RevenueReport(
            LocalDate from,
            LocalDate to,
            long invoices,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal subtotal,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal discounts,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal insurance,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal patientDue) {
    }
}
