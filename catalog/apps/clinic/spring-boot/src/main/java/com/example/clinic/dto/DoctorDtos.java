package com.example.clinic.dto;

import java.math.BigDecimal;
import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

import com.fasterxml.jackson.annotation.JsonFormat;

import jakarta.validation.Valid;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public final class DoctorDtos {

    private DoctorDtos() {
    }

    public record DoctorResponse(
            Long id,
            String fullName,
            String specialty,
            String room,
            int slotMinutes,
            @JsonFormat(shape = JsonFormat.Shape.STRING) BigDecimal consultationFee,
            List<HoursBlock> workingHours) {
    }

    public record HoursBlock(
            @NotNull DayOfWeek dayOfWeek,
            @NotNull @JsonFormat(pattern = "HH:mm") LocalTime start,
            @NotNull @JsonFormat(pattern = "HH:mm") LocalTime end) {
    }

    /** Replaces the doctor's whole weekly timetable. */
    public record WorkingHoursRequest(@NotNull @Size(max = 21) List<@Valid HoursBlock> blocks) {
    }

    public record Slot(LocalDateTime startsAt, LocalDateTime endsAt) {
    }

    public record DaySlotsResponse(Long doctorId, LocalDate date, List<Slot> slots) {
    }
}
