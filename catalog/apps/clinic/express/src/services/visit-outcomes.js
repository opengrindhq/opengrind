// Closing a visit once it has started: the patient came (completed) or didn't (no-show). Only the appointment's
// doctor or the front desk may do it.
const { ApiError } = require('../errors');
const { AppointmentStatus, Role } = require('../models');
const { blankToNull } = require('./text');

class VisitOutcomeService {
  constructor({ appointments, appointmentService, invoiceService, mapper, clinicTime }) {
    Object.assign(this, { appointments, appointmentService, invoiceService, mapper, clinicTime });
  }

  async complete(actor, appointmentId, note) {
    const appointment = await this.loadForOutcome(actor, appointmentId);
    if (appointment.status !== AppointmentStatus.BOOKED) {
      throw ApiError.conflict('only a booked appointment can be completed');
    }
    appointment.complete(blankToNull(note));
    return this.mapper.toResponse(await this.appointments.save(appointment));
  }

  /** Records that the patient didn't come. With `chargeFee`, also issues an invoice for the missed-appointment fee. */
  async markNoShow(actor, appointmentId, note, chargeFee) {
    const appointment = await this.loadForOutcome(actor, appointmentId);
    if (appointment.status !== AppointmentStatus.BOOKED) {
      throw ApiError.conflict('only a booked appointment can be marked as a no-show');
    }
    appointment.markNoShow(blankToNull(note));
    const saved = await this.appointments.save(appointment);
    if (chargeFee) await this.invoiceService.chargeNoShowFee(saved);
    return this.mapper.toResponse(saved);
  }

  async loadForOutcome(actor, appointmentId) {
    const appointment = await this.appointmentService.find(appointmentId);
    if (actor.role === Role.DOCTOR && !actor.isDoctor(appointment.doctor)) {
      throw ApiError.forbidden('not your patient\'s appointment');
    }
    if (this.clinicTime.now() < appointment.startsAt) throw ApiError.conflict('the appointment has not started yet');
    return appointment;
  }
}

module.exports = { VisitOutcomeService };
