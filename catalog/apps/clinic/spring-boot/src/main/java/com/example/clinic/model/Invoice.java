package com.example.clinic.model;

import java.math.BigDecimal;
import java.time.Instant;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.OrderBy;

/**
 * The bill for one appointment. The four amounts are stored as computed when the invoice was
 * made, so a later change to a patient's insurance doesn't rewrite old bills.
 */
@Entity
public class Invoice {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @Column(name = "invoice_number", nullable = false, unique = true, length = 20)
    private String number;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "appointment_id", nullable = false, unique = true)
    private Appointment appointment;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "patient_id", nullable = false)
    private Patient patient;

    @Enumerated(EnumType.STRING)
    @Column(nullable = false, length = 10)
    private InvoiceStatus status = InvoiceStatus.DRAFT;

    @Column(nullable = false)
    private int discountPercent;

    @Column(nullable = false, precision = 12, scale = 2)
    private BigDecimal subtotal;

    @Column(nullable = false, precision = 12, scale = 2)
    private BigDecimal discount;

    @Column(nullable = false, precision = 12, scale = 2)
    private BigDecimal insuranceShare;

    @Column(nullable = false, precision = 12, scale = 2)
    private BigDecimal patientDue;

    @OneToMany(mappedBy = "invoice", cascade = CascadeType.ALL, orphanRemoval = true)
    @OrderBy("id ASC")
    private List<InvoiceLine> lines = new ArrayList<>();

    @Column(nullable = false)
    private Instant createdAt;

    private Instant issuedAt;

    private Instant paidAt;

    protected Invoice() {
    }

    public Invoice(String number, Appointment appointment, Instant createdAt) {
        this.number = number;
        this.appointment = appointment;
        this.patient = appointment.getPatient();
        this.createdAt = createdAt;
    }

    public Long getId() {
        return id;
    }

    public String getNumber() {
        return number;
    }

    public Appointment getAppointment() {
        return appointment;
    }

    public Patient getPatient() {
        return patient;
    }

    public InvoiceStatus getStatus() {
        return status;
    }

    public int getDiscountPercent() {
        return discountPercent;
    }

    public BigDecimal getSubtotal() {
        return subtotal;
    }

    public BigDecimal getDiscount() {
        return discount;
    }

    public BigDecimal getInsuranceShare() {
        return insuranceShare;
    }

    public BigDecimal getPatientDue() {
        return patientDue;
    }

    public List<InvoiceLine> getLines() {
        return lines;
    }

    public Instant getCreatedAt() {
        return createdAt;
    }

    public Instant getIssuedAt() {
        return issuedAt;
    }

    public Instant getPaidAt() {
        return paidAt;
    }

    public void addLine(InvoiceLine line) {
        line.setInvoice(this);
        lines.add(line);
    }

    public void setTotals(int discountPercent, BigDecimal subtotal, BigDecimal discount,
            BigDecimal insuranceShare, BigDecimal patientDue) {
        this.discountPercent = discountPercent;
        this.subtotal = subtotal;
        this.discount = discount;
        this.insuranceShare = insuranceShare;
        this.patientDue = patientDue;
    }

    public void issue(Instant at) {
        this.status = InvoiceStatus.ISSUED;
        this.issuedAt = at;
    }

    public void pay(Instant at) {
        this.status = InvoiceStatus.PAID;
        this.paidAt = at;
    }

    public void voidInvoice() {
        this.status = InvoiceStatus.VOID;
    }
}
