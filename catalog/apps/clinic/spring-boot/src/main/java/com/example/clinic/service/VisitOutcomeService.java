package com.example.clinic.service;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.dto.AppointmentDtos.AppointmentResponse;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.AppointmentStatus;
import com.example.clinic.model.Role;
import com.example.clinic.security.CurrentUser;
import com.example.clinic.util.ClinicTime;

/**
 * Closing a visit once it has started: the patient came (completed) or didn't (no-show).
 * Only the appointment's doctor or the front desk may do it.
 */
@Service
public class VisitOutcomeService {

    private final AppointmentService appointmentService;
    private final InvoiceService invoiceService;
    private final AppointmentMapper mapper;
    private final CurrentUser currentUser;
    private final ClinicTime clinicTime;

    public VisitOutcomeService(AppointmentService appointmentService, InvoiceService invoiceService,
            AppointmentMapper mapper, CurrentUser currentUser, ClinicTime clinicTime) {
        this.appointmentService = appointmentService;
        this.invoiceService = invoiceService;
        this.mapper = mapper;
        this.currentUser = currentUser;
        this.clinicTime = clinicTime;
    }

    @Transactional
    public AppointmentResponse complete(Long id, String note) {
        Appointment appointment = loadForOutcome(id);
        if (appointment.getStatus() != AppointmentStatus.BOOKED) {
            throw ApiException.conflict("only a booked appointment can be completed");
        }
        appointment.complete(blankToNull(note));
        return mapper.toResponse(appointment);
    }

    /**
     * Records that the patient didn't come. With {@code chargeFee}, also issues an invoice for
     * the clinic's missed-appointment fee.
     */
    @Transactional
    public AppointmentResponse markNoShow(Long id, String note, boolean chargeFee) {
        Appointment appointment = loadForOutcome(id);
        if (appointment.getStatus() != AppointmentStatus.BOOKED) {
            throw ApiException.conflict("only a booked appointment can be marked as a no-show");
        }
        appointment.markNoShow(blankToNull(note));
        if (chargeFee) {
            invoiceService.chargeNoShowFee(appointment);
        }
        return mapper.toResponse(appointment);
    }

    private Appointment loadForOutcome(Long id) {
        Appointment appointment = appointmentService.find(id);
        if (currentUser.role() == Role.DOCTOR && !currentUser.isDoctor(appointment.getDoctor())) {
            throw ApiException.forbidden("not your patient's appointment");
        }
        if (clinicTime.now().isBefore(appointment.getStartsAt())) {
            throw ApiException.conflict("the appointment has not started yet");
        }
        return appointment;
    }

    private static String blankToNull(String text) {
        return text == null || text.isBlank() ? null : text.trim();
    }
}
