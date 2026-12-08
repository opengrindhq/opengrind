package com.example.clinic.model;

/** DRAFT -> ISSUED -> PAID; a DRAFT or ISSUED invoice may be VOIDed. */
public enum InvoiceStatus {
    DRAFT,
    ISSUED,
    PAID,
    VOID
}
