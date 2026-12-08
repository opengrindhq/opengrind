const { Doctor, Invoice, InvoiceLine, Patient } = require('../models');

class InvoiceRepository {
  constructor(store) {
    this.store = store;
    this.table = store.invoices;
  }

  /** An invoice with its lines, its patient and its appointment's doctor. */
  async byId(id) {
    const row = this.table.get(id);
    return row && this.full(row);
  }

  async existsForAppointment(appointmentId) {
    return this.table.count((i) => i.appointmentId === appointmentId) > 0;
  }

  async idForAppointment(appointmentId) {
    return this.table.find((i) => i.appointmentId === appointmentId)?.id ?? null;
  }

  async forPatientNewestFirst(patientId) {
    return this.table
      .where((i) => i.patientId === patientId)
      .sort((a, b) => b.createdAt - a.createdAt || b.id - a.id)
      .map((row) => this.full(row));
  }

  async count() {
    return this.table.count();
  }

  /** Saves a new invoice and its lines. */
  async insert(invoice) {
    const { lines, patient, doctor, ...row } = invoice;
    const saved = this.table.insert(row);
    for (const line of lines) {
      const { id, ...values } = line;
      this.store.invoiceLines.insert({ ...values, invoiceId: saved.id });
    }
    return this.full(saved);
  }

  /** Saves a changed invoice; its lines never change. */
  async save(invoice) {
    const { lines, patient, doctor, ...row } = invoice;
    return this.full(this.table.update(row));
  }

  /** Totals of the invoices with one of these statuses that were issued in [start, end); a sum of none is null. */
  async revenue(statuses, start, end) {
    const rows = this.table.where((i) => statuses.includes(i.status) && i.issuedAt != null && i.issuedAt >= start &&
      i.issuedAt < end);
    const sum = (column) => (rows.length ? rows.reduce((total, i) => total + i[column], 0) : null);
    return {
      invoices: rows.length,
      subtotal: sum('subtotal'),
      discounts: sum('discount'),
      insurance: sum('insuranceShare'),
      patientDue: sum('patientDue'),
    };
  }

  full(row) {
    const lines = this.store.invoiceLines.where((l) => l.invoiceId === row.id).map((l) => new InvoiceLine(l));
    const appointment = this.store.appointments.get(row.appointmentId);
    const patient = this.store.patients.get(row.patientId);
    const doctor = this.store.doctors.get(appointment.doctorId);
    return new Invoice({
      ...row,
      lines,
      patient: new Patient({ ...patient, fullName: this.store.users.get(patient.userId).fullName }),
      doctor: new Doctor({ ...doctor, fullName: this.store.users.get(doctor.userId).fullName }),
    });
  }
}

module.exports = { InvoiceRepository };
