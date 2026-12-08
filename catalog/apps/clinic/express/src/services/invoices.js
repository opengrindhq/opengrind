const { ApiError } = require('../errors');
const { AppointmentStatus, Invoice, InvoiceLine, InvoiceStatus } = require('../models');
const formats = require('../util/formats');
const money = require('../util/money');
const { calculate } = require('./invoice-calculator');

const NO_SHOW_FEE_LINE = 'Missed appointment fee';

class InvoiceService {
  constructor({ invoices, appointments, settings, clock, clinicTime }) {
    Object.assign(this, { invoices, appointments, settings, clock, clinicTime });
  }

  /** A draft invoice for a completed visit, by its doctor or the desk. One per appointment. */
  async create(actor, data) {
    const appointment = await this.appointments.byId(data.appointmentId);
    if (!appointment) throw ApiError.notFound('appointment', data.appointmentId);
    if (!actor.isAdmin && !actor.isDoctor(appointment.doctor)) {
      throw ApiError.forbidden('only the appointment\'s doctor or an admin can bill it');
    }
    if (appointment.status !== AppointmentStatus.COMPLETED) {
      throw ApiError.conflict('only a completed appointment can be invoiced');
    }
    if (await this.invoices.existsForAppointment(appointment.id)) {
      throw ApiError.conflict('this appointment already has an invoice');
    }
    const lines = data.lines.map((item) => ({
      description: item.description.trim(), quantity: Number(item.quantity), unitPrice: money.of(item.unitPrice),
    }));
    const invoice = await this.build(appointment, lines, data.discountPercent, appointment.patient.insuranceCoverPercent);
    return toResponse(invoice);
  }

  /**
   * Bills the missed-appointment fee for a no-show and issues it at once. Insurers don't pay for missed visits, so the
   * patient owes all of it.
   */
  async chargeNoShowFee(appointment) {
    if (await this.invoices.existsForAppointment(appointment.id)) {
      throw ApiError.conflict('this appointment already has an invoice');
    }
    const fee = { description: NO_SHOW_FEE_LINE, quantity: 1, unitPrice: money.of(this.settings.noShowFee) };
    const invoice = await this.build(appointment, [fee], 0, 0);
    invoice.issue(this.clock.now());
    return this.invoices.save(invoice);
  }

  async get(actor, invoiceId) {
    const invoice = await this.find(invoiceId);
    if (!(actor.isAdmin || actor.isPatient(invoice.patient) || actor.isDoctor(invoice.doctor))) {
      throw ApiError.forbidden('not your invoice');
    }
    return toResponse(invoice);
  }

  async mine(actor) {
    const patient = await actor.patient();
    return (await this.invoices.forPatientNewestFirst(patient.id)).map(toResponse);
  }

  async issue(invoiceId) {
    const invoice = await this.find(invoiceId);
    if (invoice.status !== InvoiceStatus.DRAFT) throw ApiError.conflict('only a draft invoice can be issued');
    invoice.issue(this.clock.now());
    return toResponse(await this.invoices.save(invoice));
  }

  async pay(actor, invoiceId) {
    const invoice = await this.find(invoiceId);
    if (!actor.isAdmin && !actor.isPatient(invoice.patient)) {
      throw ApiError.forbidden('not your invoice');
    }
    if (invoice.status !== InvoiceStatus.ISSUED) throw ApiError.conflict('only an issued invoice can be paid');
    invoice.pay(this.clock.now());
    return toResponse(await this.invoices.save(invoice));
  }

  async void(invoiceId) {
    const invoice = await this.find(invoiceId);
    if (invoice.status === InvoiceStatus.PAID || invoice.status === InvoiceStatus.VOID) {
      throw ApiError.conflict('a paid or void invoice can\'t be voided');
    }
    invoice.void();
    return toResponse(await this.invoices.save(invoice));
  }

  async build(appointment, lines, discountPercent, coverPercent) {
    const totals = calculate(lines, discountPercent, coverPercent);
    return this.invoices.insert(new Invoice({
      number: await this.nextNumber(), appointmentId: appointment.id, patientId: appointment.patientId,
      discountPercent, subtotal: totals.subtotal, discount: totals.discount, insuranceShare: totals.insuranceShare,
      patientDue: totals.patientDue, createdAt: this.clock.now(),
      lines: lines.map((line, i) => new InvoiceLine({ ...line, amount: totals.lineAmounts[i] })),
    }));
  }

  /** INV-<year>-<five digits>, counting every invoice the clinic has made. */
  async nextNumber() {
    const following = (await this.invoices.count()) + 1;
    return `INV-${this.clinicTime.today().getUTCFullYear()}-${String(following).padStart(5, '0')}`;
  }

  async find(invoiceId) {
    const invoice = await this.invoices.byId(invoiceId);
    if (!invoice) throw ApiError.notFound('invoice', invoiceId);
    return invoice;
  }
}

function toResponse(invoice) {
  return {
    id: invoice.id,
    number: invoice.number,
    appointmentId: invoice.appointmentId,
    patientId: invoice.patientId,
    status: invoice.status,
    lines: invoice.lines.map((line) => ({
      description: line.description, quantity: line.quantity, unitPrice: money.text(line.unitPrice),
      amount: money.text(line.amount),
    })),
    discountPercent: invoice.discountPercent,
    subtotal: money.text(invoice.subtotal),
    discount: money.text(invoice.discount),
    insuranceShare: money.text(invoice.insuranceShare),
    patientDue: money.text(invoice.patientDue),
    issuedAt: formats.instant(invoice.issuedAt),
    paidAt: formats.instant(invoice.paidAt),
  };
}

module.exports = { InvoiceService, NO_SHOW_FEE_LINE };
