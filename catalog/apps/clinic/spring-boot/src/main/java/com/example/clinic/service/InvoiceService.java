package com.example.clinic.service;

import java.time.Clock;
import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.clinic.config.ClinicProperties;
import com.example.clinic.dto.InvoiceDtos.CreateInvoiceRequest;
import com.example.clinic.dto.InvoiceDtos.InvoiceResponse;
import com.example.clinic.dto.InvoiceDtos.LineResponse;
import com.example.clinic.exception.ApiException;
import com.example.clinic.model.Appointment;
import com.example.clinic.model.AppointmentStatus;
import com.example.clinic.model.Invoice;
import com.example.clinic.model.InvoiceLine;
import com.example.clinic.model.InvoiceStatus;
import com.example.clinic.repository.AppointmentRepository;
import com.example.clinic.repository.InvoiceRepository;
import com.example.clinic.security.CurrentUser;
import com.example.clinic.service.InvoiceCalculator.Line;
import com.example.clinic.service.InvoiceCalculator.Totals;
import com.example.clinic.util.ClinicTime;
import com.example.clinic.util.Money;

@Service
public class InvoiceService {

    static final String NO_SHOW_FEE_LINE = "Missed appointment fee";

    private final InvoiceRepository invoices;
    private final AppointmentRepository appointments;
    private final InvoiceCalculator calculator;
    private final CurrentUser currentUser;
    private final ClinicTime clinicTime;
    private final Clock clock;
    private final ClinicProperties properties;

    public InvoiceService(InvoiceRepository invoices, AppointmentRepository appointments,
            InvoiceCalculator calculator, CurrentUser currentUser, ClinicTime clinicTime, Clock clock,
            ClinicProperties properties) {
        this.invoices = invoices;
        this.appointments = appointments;
        this.calculator = calculator;
        this.currentUser = currentUser;
        this.clinicTime = clinicTime;
        this.clock = clock;
        this.properties = properties;
    }

    /** A draft invoice for a completed visit, by its doctor or the desk. One per appointment. */
    @Transactional
    public InvoiceResponse create(CreateInvoiceRequest request) {
        Appointment appointment = appointments.findById(request.appointmentId())
                .orElseThrow(() -> ApiException.notFound("appointment", request.appointmentId()));
        if (!currentUser.isAdmin() && !currentUser.isDoctor(appointment.getDoctor())) {
            throw ApiException.forbidden("only the appointment's doctor or an admin can bill it");
        }
        if (appointment.getStatus() != AppointmentStatus.COMPLETED) {
            throw ApiException.conflict("only a completed appointment can be invoiced");
        }
        if (invoices.existsByAppointmentId(appointment.getId())) {
            throw ApiException.conflict("this appointment already has an invoice");
        }
        List<Line> lines = request.lines().stream()
                .map(l -> new Line(l.description().trim(), l.quantity(), Money.of(l.unitPrice())))
                .toList();
        int cover = appointment.getPatient().getInsuranceCoverPercent();
        Invoice invoice = build(appointment, lines, request.discountPercent(), cover);
        return toResponse(invoices.save(invoice));
    }

    /**
     * Bills the missed-appointment fee for a no-show and issues it at once. Insurers don't pay
     * for missed visits, so the patient owes all of it.
     */
    @Transactional
    public Invoice chargeNoShowFee(Appointment appointment) {
        if (invoices.existsByAppointmentId(appointment.getId())) {
            throw ApiException.conflict("this appointment already has an invoice");
        }
        Invoice invoice = build(appointment, List.of(new Line(NO_SHOW_FEE_LINE, 1, Money.of(properties.noShowFee()))),
                0, 0);
        invoice.issue(clock.instant());
        return invoices.save(invoice);
    }

    @Transactional(readOnly = true)
    public InvoiceResponse get(Long id) {
        Invoice invoice = find(id);
        requireCanRead(invoice);
        return toResponse(invoice);
    }

    @Transactional(readOnly = true)
    public List<InvoiceResponse> mine() {
        Long patientId = currentUser.patient().getId();
        return invoices.findByPatientIdOrderByCreatedAtDesc(patientId).stream().map(this::toResponse).toList();
    }

    @Transactional
    public InvoiceResponse issue(Long id) {
        Invoice invoice = find(id);
        if (invoice.getStatus() != InvoiceStatus.DRAFT) {
            throw ApiException.conflict("only a draft invoice can be issued");
        }
        invoice.issue(clock.instant());
        return toResponse(invoice);
    }

    @Transactional
    public InvoiceResponse pay(Long id) {
        Invoice invoice = find(id);
        if (!currentUser.isAdmin() && !currentUser.isPatient(invoice.getPatient())) {
            throw ApiException.forbidden("not your invoice");
        }
        if (invoice.getStatus() != InvoiceStatus.ISSUED) {
            throw ApiException.conflict("only an issued invoice can be paid");
        }
        invoice.pay(clock.instant());
        return toResponse(invoice);
    }

    @Transactional
    public InvoiceResponse voidInvoice(Long id) {
        Invoice invoice = find(id);
        if (invoice.getStatus() == InvoiceStatus.PAID || invoice.getStatus() == InvoiceStatus.VOID) {
            throw ApiException.conflict("a paid or void invoice can't be voided");
        }
        invoice.voidInvoice();
        return toResponse(invoice);
    }

    private Invoice build(Appointment appointment, List<Line> lines, int discountPercent, int coverPercent) {
        Totals totals = calculator.calculate(lines, discountPercent, coverPercent);
        Invoice invoice = new Invoice(nextNumber(), appointment, clock.instant());
        for (int i = 0; i < lines.size(); i++) {
            Line line = lines.get(i);
            invoice.addLine(new InvoiceLine(line.description(), line.quantity(), line.unitPrice(),
                    totals.lineAmounts().get(i)));
        }
        invoice.setTotals(discountPercent, totals.subtotal(), totals.discount(), totals.insuranceShare(),
                totals.patientDue());
        return invoice;
    }

    /** INV-<year>-<five digits>, counting every invoice the clinic has made. */
    private String nextNumber() {
        long next = invoices.count() + 1;
        return String.format("INV-%d-%05d", clinicTime.today().getYear(), next);
    }

    private Invoice find(Long id) {
        return invoices.findWithLinesById(id).orElseThrow(() -> ApiException.notFound("invoice", id));
    }

    private void requireCanRead(Invoice invoice) {
        if (currentUser.isAdmin() || currentUser.isPatient(invoice.getPatient())
                || currentUser.isDoctor(invoice.getAppointment().getDoctor())) {
            return;
        }
        throw ApiException.forbidden("not your invoice");
    }

    InvoiceResponse toResponse(Invoice invoice) {
        List<LineResponse> lines = invoice.getLines().stream()
                .map(l -> new LineResponse(l.getDescription(), l.getQuantity(), l.getUnitPrice(), l.getAmount()))
                .toList();
        return new InvoiceResponse(invoice.getId(), invoice.getNumber(), invoice.getAppointment().getId(),
                invoice.getPatient().getId(), invoice.getStatus(), lines, invoice.getDiscountPercent(),
                invoice.getSubtotal(), invoice.getDiscount(), invoice.getInsuranceShare(), invoice.getPatientDue(),
                invoice.getIssuedAt(), invoice.getPaidAt());
    }
}
