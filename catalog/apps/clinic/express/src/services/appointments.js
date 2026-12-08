// Booking, moving and cancelling appointments, and the patient's own list.
const { ApiError } = require('../errors');
const { Appointment } = require('../models');
const { addDays, addMs, dayOf, sameTime } = require('../util/dates');
const { blankToNull } = require('./text');

const HOUR = 60 * 60 * 1000;

class AppointmentService {
  constructor({ appointments, patients, doctorService, mapper, settings, clock, clinicTime }) {
    Object.assign(this, { appointments, patients, doctorService, mapper, settings, clock, clinicTime });
  }

  async book(actor, data) {
    const patient = await this.bookingFor(actor, data.patientId);
    const doctor = await this.doctorService.find(data.doctorId);
    const slot = await this.checkSlot(doctor, data.startsAt);
    if ((await this.appointments.doctorOverlaps(doctor.id, slot.start, slot.end)).length) {
      throw ApiError.conflict('that time is already taken');
    }
    if ((await this.appointments.patientOverlaps(patient.id, slot.start, slot.end)).length) {
      throw ApiError.conflict('the patient already has an appointment at that time');
    }
    const appointment = await this.appointments.insert(new Appointment({
      doctorId: doctor.id, patientId: patient.id, startsAt: slot.start, endsAt: slot.end,
      reason: blankToNull(data.reason), createdAt: this.clock.now(),
    }));
    return this.mapper.toResponse(appointment);
  }

  async get(actor, appointmentId) {
    const appointment = await this.find(appointmentId);
    if (!actor.isAdmin && !actor.isPatient(appointment.patient) && !actor.isDoctor(appointment.doctor)) {
      throw ApiError.forbidden('not your appointment');
    }
    return this.mapper.toResponse(appointment);
  }

  /** The signed-in patient's appointments, earliest first, one page at a time; `pageIndex` is 0 for the first page. */
  async mine(actor, pageIndex, size) {
    const patient = await actor.patient();
    const { items, total } = await this.appointments.pageForPatient(patient.id, pageIndex * size, size);
    return { page: pageIndex + 1, size, total, items: await this.mapper.toResponses(items) };
  }

  async reschedule(actor, appointmentId, newStart) {
    const appointment = await this.find(appointmentId);
    requirePatientOrAdmin(actor, appointment);
    this.requireBookedAndNotStarted(appointment, 'moved');
    const slot = await this.checkSlot(appointment.doctor, newStart);
    let others = await this.appointments.doctorOverlaps(appointment.doctorId, slot.start, slot.end);
    if (others.some((other) => other.id !== appointment.id)) throw ApiError.conflict('that time is already taken');
    others = await this.appointments.patientOverlaps(appointment.patientId, slot.start, slot.end);
    if (others.some((other) => other.id !== appointment.id)) {
      throw ApiError.conflict('the patient already has an appointment at that time');
    }
    appointment.moveTo(slot.start, slot.end);
    return this.mapper.toResponse(await this.appointments.save(appointment));
  }

  /**
   * Cancels a booked appointment. Cancelling less than the clinic's notice period before the start is allowed but
   * recorded as a late cancellation.
   */
  async cancel(actor, appointmentId) {
    const appointment = await this.find(appointmentId);
    requirePatientOrAdmin(actor, appointment);
    this.requireBookedAndNotStarted(appointment, 'cancelled');
    const late = addMs(this.now(), this.settings.lateCancelHours * HOUR) > appointment.startsAt;
    appointment.cancel(this.clock.now(), late);
    return this.mapper.toResponse(await this.appointments.save(appointment));
  }

  async find(appointmentId) {
    const appointment = await this.appointments.byId(appointmentId);
    if (!appointment) throw ApiError.notFound('appointment', appointmentId);
    return appointment;
  }

  /** Checks that `start` is a slot the doctor offers and that it can still be booked, and returns the slot. */
  async checkSlot(doctor, start) {
    if (start.getUTCSeconds() || start.getUTCMilliseconds()) {
      throw ApiError.badRequest('startsAt: must be on a whole minute');
    }
    const now = this.now();
    if (start < now) throw ApiError.badRequest('startsAt: cannot book a time in the past');
    const window = this.settings.bookingWindowDays;
    if (start > addDays(now, window)) throw ApiError.badRequest(`startsAt: bookings open ${window} days ahead`);
    const slot = (await this.doctorService.slotsOf(doctor, dayOf(start))).find((s) => sameTime(s.start, start));
    if (!slot) throw ApiError.badRequest('startsAt: not one of the doctor\'s slots');
    return slot;
  }

  now() {
    return this.clinicTime.now();
  }

  async bookingFor(actor, patientId) {
    if (actor.isAdmin) {
      if (patientId == null) throw ApiError.badRequest('patientId: is required when the desk books');
      const patient = await this.patients.byId(patientId);
      if (!patient) throw ApiError.notFound('patient', patientId);
      return patient;
    }
    const me = await actor.patient();
    if (patientId != null && patientId !== me.id) throw ApiError.forbidden('patients can only book for themselves');
    return me;
  }

  requireBookedAndNotStarted(appointment, verb) {
    if (!appointment.isBooked) throw ApiError.conflict(`only a booked appointment can be ${verb}`);
    if (appointment.startsAt <= this.now()) throw ApiError.conflict('the appointment has already started');
  }
}

function requirePatientOrAdmin(actor, appointment) {
  if (!actor.isAdmin && !actor.isPatient(appointment.patient)) throw ApiError.forbidden('not your appointment');
}

module.exports = { AppointmentService };
