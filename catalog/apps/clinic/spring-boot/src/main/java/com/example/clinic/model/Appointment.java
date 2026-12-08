package com.example.clinic.model;

import java.time.Instant;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Index;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

/**
 * A visit. {@code startsAt} and {@code endsAt} are the clinic's local wall-clock times.
 */
@Entity
@Table(indexes = {
        @Index(name = "idx_appointment_doctor_start", columnList = "doctor_id, startsAt"),
        @Index(name = "idx_appointment_patient_start", columnList = "patient_id, startsAt")
})
public class Appointment {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "doctor_id", nullable = false)
    private Doctor doctor;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "patient_id", nullable = false)
    private Patient patient;

    @Column(nullable = false)
    private LocalDateTime startsAt;

    @Column(nullable = false)
    private LocalDateTime endsAt;

    @Enumerated(EnumType.STRING)
    @Column(nullable = false, length = 16)
    private AppointmentStatus status = AppointmentStatus.BOOKED;

    @Column(length = 200)
    private String reason;

    /** What the doctor or the desk wrote when closing the visit. */
    @Column(length = 500)
    private String note;

    /** Cancelled closer to the start than the clinic allows. */
    @Column(nullable = false)
    private boolean lateCancellation;

    private Instant cancelledAt;

    private Instant reminderSentAt;

    @Column(nullable = false)
    private Instant createdAt;

    protected Appointment() {
    }

    public Appointment(Doctor doctor, Patient patient, LocalDateTime startsAt, LocalDateTime endsAt,
            String reason, Instant createdAt) {
        this.doctor = doctor;
        this.patient = patient;
        this.startsAt = startsAt;
        this.endsAt = endsAt;
        this.reason = reason;
        this.createdAt = createdAt;
    }

    public Long getId() {
        return id;
    }

    public Doctor getDoctor() {
        return doctor;
    }

    public Patient getPatient() {
        return patient;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public LocalDateTime getEndsAt() {
        return endsAt;
    }

    public AppointmentStatus getStatus() {
        return status;
    }

    public String getReason() {
        return reason;
    }

    public String getNote() {
        return note;
    }

    public boolean isLateCancellation() {
        return lateCancellation;
    }

    public Instant getCancelledAt() {
        return cancelledAt;
    }

    public Instant getReminderSentAt() {
        return reminderSentAt;
    }

    public Instant getCreatedAt() {
        return createdAt;
    }

    public boolean isBooked() {
        return status == AppointmentStatus.BOOKED;
    }

    public void moveTo(LocalDateTime newStart, LocalDateTime newEnd) {
        this.startsAt = newStart;
        this.endsAt = newEnd;
        this.reminderSentAt = null;
    }

    public void cancel(Instant at, boolean late) {
        this.status = AppointmentStatus.CANCELLED;
        this.cancelledAt = at;
        this.lateCancellation = late;
    }

    public void complete(String note) {
        this.status = AppointmentStatus.COMPLETED;
        this.note = note;
    }

    public void markNoShow(String note) {
        this.status = AppointmentStatus.NO_SHOW;
        this.note = note;
    }

    public void markReminderSent(Instant at) {
        this.reminderSentAt = at;
    }
}
