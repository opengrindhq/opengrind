package com.example.clinic.dto;

import java.time.LocalDate;

import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.Size;

public final class PatientDtos {

    private PatientDtos() {
    }

    public record PatientResponse(
            Long id,
            String fullName,
            String email,
            LocalDate dateOfBirth,
            String phone,
            String insurer,
            int insuranceCoverPercent) {
    }

    /** Sets or clears a patient's insurance: a null insurer means none. */
    public record InsuranceRequest(@Size(max = 80) String insurer, @Min(0) @Max(100) int coverPercent) {
    }

    public record AttendanceResponse(Long patientId, long completed, long noShows, long lateCancellations,
            long upcoming) {
    }
}
