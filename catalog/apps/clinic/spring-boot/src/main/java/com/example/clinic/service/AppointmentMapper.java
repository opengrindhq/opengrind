package com.example.clinic.service;

import org.springframework.stereotype.Component;

import com.example.clinic.dto.AppointmentDtos.AppointmentResponse;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.Invoice;
import com.example.clinic.repository.InvoiceRepository;

/** Builds the API's view of an appointment. Call it inside a transaction: it reads lazy links. */
@Component
public class AppointmentMapper {

    private final InvoiceRepository invoices;

    public AppointmentMapper(InvoiceRepository invoices) {
        this.invoices = invoices;
    }

    public AppointmentResponse toResponse(Appointment a) {
        Long invoiceId = invoices.findByAppointmentId(a.getId()).map(Invoice::getId).orElse(null);
        return new AppointmentResponse(a.getId(), a.getDoctor().getId(), a.getDoctor().getFullName(),
                a.getPatient().getId(), a.getPatient().getFullName(), a.getStartsAt(), a.getEndsAt(),
                a.getStatus(), a.getReason(), a.getNote(), a.isLateCancellation(), invoiceId);
    }
}
