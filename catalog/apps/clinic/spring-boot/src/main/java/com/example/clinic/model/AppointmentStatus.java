package com.example.clinic.model;

/**
 * BOOKED is the only open state. A doctor or the front desk closes a visit as COMPLETED or
 * NO_SHOW once it has started; a patient or the front desk may CANCEL it before then.
 */
public enum AppointmentStatus {
    BOOKED,
    COMPLETED,
    NO_SHOW,
    CANCELLED
}
