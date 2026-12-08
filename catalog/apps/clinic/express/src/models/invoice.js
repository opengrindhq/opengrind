/** DRAFT -> ISSUED -> PAID; a DRAFT or ISSUED invoice may be VOIDed. */
const InvoiceStatus = Object.freeze({
  DRAFT: 'DRAFT',
  ISSUED: 'ISSUED',
  PAID: 'PAID',
  VOID: 'VOID',
});

/**
 * The bill for one appointment. The four amounts (in cents) are kept as computed when the invoice was made, so a
 * later change to a patient's insurance doesn't rewrite old bills. `patient` and `doctor` (the appointment's) are
 * read with it and aren't saved.
 */
class Invoice {
  constructor({ id = null, number, appointmentId, patientId, status = InvoiceStatus.DRAFT, discountPercent = 0,
    subtotal, discount, insuranceShare, patientDue, createdAt, issuedAt = null, paidAt = null, lines = [],
    patient = null, doctor = null }) {
    Object.assign(this, { id, number, appointmentId, patientId, status, discountPercent, subtotal, discount,
      insuranceShare, patientDue, createdAt, issuedAt, paidAt, lines, patient, doctor });
  }

  issue(at) {
    this.status = InvoiceStatus.ISSUED;
    this.issuedAt = at;
  }

  pay(at) {
    this.status = InvoiceStatus.PAID;
    this.paidAt = at;
  }

  void() {
    this.status = InvoiceStatus.VOID;
  }
}

class InvoiceLine {
  constructor({ id = null, invoiceId = null, description, quantity, unitPrice, amount }) {
    Object.assign(this, { id, invoiceId, description, quantity, unitPrice, amount });
  }
}

module.exports = { InvoiceStatus, Invoice, InvoiceLine };
