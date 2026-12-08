/**
 * BOOKED is the only open state. A doctor or the front desk closes a visit as COMPLETED or NO_SHOW once it has
 * started; a patient or the front desk may cancel it before then.
 */
const AppointmentStatus = Object.freeze({
  BOOKED: 'BOOKED',
  COMPLETED: 'COMPLETED',
  NO_SHOW: 'NO_SHOW',
  CANCELLED: 'CANCELLED',
});

/**
 * A visit. `startsAt` and `endsAt` are the clinic's local wall-clock times; the other times are UTC. `doctor` and
 * `patient` are read with it and aren't saved.
 */
class Appointment {
  constructor({ id = null, doctorId, patientId, startsAt, endsAt, status = AppointmentStatus.BOOKED, reason = null,
    note = null, lateCancellation = false, cancelledAt = null, reminderSentAt = null, createdAt, doctor = null,
    patient = null }) {
    // note is what the doctor or the desk wrote when closing the visit; lateCancellation, that it was cancelled
    // closer to the start than the clinic allows.
    Object.assign(this, { id, doctorId, patientId, startsAt, endsAt, status, reason, note, lateCancellation,
      cancelledAt, reminderSentAt, createdAt, doctor, patient });
  }

  get isBooked() {
    return this.status === AppointmentStatus.BOOKED;
  }

  moveTo(startsAt, endsAt) {
    this.startsAt = startsAt;
    this.endsAt = endsAt;
    this.reminderSentAt = null;
  }

  cancel(at, late) {
    this.status = AppointmentStatus.CANCELLED;
    this.cancelledAt = at;
    this.lateCancellation = late;
  }

  complete(note) {
    this.status = AppointmentStatus.COMPLETED;
    this.note = note;
  }

  markNoShow(note) {
    this.status = AppointmentStatus.NO_SHOW;
    this.note = note;
  }

  markReminderSent(at) {
    this.reminderSentAt = at;
  }
}

module.exports = { AppointmentStatus, Appointment };
