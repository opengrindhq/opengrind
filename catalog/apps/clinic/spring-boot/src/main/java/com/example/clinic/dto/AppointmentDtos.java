package com.example.clinic.dto;

import java.time.LocalDateTime;

import com.example.clinic.model.AppointmentStatus;

import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public final class AppointmentDtos {

    private AppointmentDtos() {
    }

    /**
     * {@code patientId} is for the front desk booking on a patient's behalf; a patient books for
     * themselves and leaves it out.
     */
    public record BookingRequest(
            @NotNull Long doctorId,
            @NotNull LocalDateTime startsAt,
            @Size(max = 200) String reason,
            Long patientId) {
    }

    public record RescheduleRequest(@NotNull LocalDateTime startsAt) {
    }

    /** The optional body of the complete call. */
    public record CompleteRequest(@Size(max = 500) String note) {
    }

    /** The optional body of the no-show call; without one, nothing is noted and no fee is charged. */
    public static class NoShowRequest {

        @Size(max = 500)
        private String note;

        private boolean chargeFee;

        public String getNote() {
            return note;
        }

        public void setNote(String note) {
            this.note = note;
        }

        public boolean isChargeFee() {
            return chargeFee;
        }

        public void setChargeFee(boolean chargeFee) {
            this.chargeFee = chargeFee;
        }
    }

    public record AppointmentResponse(
            Long id,
            Long doctorId,
            String doctorName,
            Long patientId,
            String patientName,
            LocalDateTime startsAt,
            LocalDateTime endsAt,
            AppointmentStatus status,
            String reason,
            String note,
            boolean lateCancellation,
            Long invoiceId) {
    }
}
