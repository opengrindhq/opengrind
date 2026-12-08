const { Appointment, AppointmentStatus, Doctor, Patient } = require('../models');

const byStart = (a, b) => a.startsAt - b.startsAt || a.id - b.id;

class AppointmentRepository {
  constructor(store) {
    this.store = store;
    this.table = store.appointments;
  }

  /** An appointment with its doctor and patient. */
  async byId(id) {
    const row = this.table.get(id);
    return row && this.joined(row);
  }

  /** The doctor's visits that aren't cancelled and share some time with [start, end). */
  async doctorOverlaps(doctorId, start, end) {
    return this.table
      .where((a) => a.doctorId === doctorId && a.startsAt < end && a.endsAt > start &&
        a.status !== AppointmentStatus.CANCELLED)
      .map((row) => new Appointment(row));
  }

  /** The patient's visits, with any doctor, that aren't cancelled and share some time with [start, end). */
  async patientOverlaps(patientId, start, end) {
    return this.table
      .where((a) => a.patientId === patientId && a.startsAt < end && a.endsAt > start &&
        a.status !== AppointmentStatus.CANCELLED)
      .map((row) => new Appointment(row));
  }

  /** One page of the patient's visits, earliest first, and how many there are in all. */
  async pageForPatient(patientId, offset, limit) {
    const visits = this.table.where((a) => a.patientId === patientId).sort(byStart);
    return { items: visits.slice(offset, offset + limit).map((row) => this.joined(row)), total: visits.length };
  }

  /** The doctor's visits starting in [start, end), cancelled ones included, in time order. */
  async doctorBetween(doctorId, start, end) {
    return this.table
      .where((a) => a.doctorId === doctorId && a.startsAt >= start && a.startsAt < end)
      .sort(byStart)
      .map((row) => this.joined(row));
  }

  async withStatus(status) {
    return this.table.where((a) => a.status === status).map((row) => this.joined(row));
  }

  async countForPatient(patientId, status) {
    return this.table.count((a) => a.patientId === patientId && a.status === status);
  }

  async countLateCancellations(patientId) {
    return this.table.count((a) => a.patientId === patientId && a.status === AppointmentStatus.CANCELLED &&
      a.lateCancellation);
  }

  async countBookedFrom(patientId, start) {
    return this.table.count((a) => a.patientId === patientId && a.status === AppointmentStatus.BOOKED &&
      a.startsAt >= start);
  }

  /** No-shows and late cancellations that started in [start, end), with their doctors. */
  async missed(start, end) {
    return this.table
      .where((a) => a.startsAt >= start && a.startsAt < end &&
        (a.status === AppointmentStatus.NO_SHOW || a.lateCancellation))
      .sort(byStart)
      .map((row) => this.joined(row));
  }

  /** How many visits starting in [start, end) have each status. */
  async statusCounts(start, end) {
    const counts = {};
    for (const a of this.table.where((row) => row.startsAt >= start && row.startsAt < end)) {
      counts[a.status] = (counts[a.status] ?? 0) + 1;
    }
    return counts;
  }

  async insert(appointment) {
    return this.joined(this.table.insert(columns(appointment)));
  }

  async save(appointment) {
    return this.joined(this.table.update(columns(appointment)));
  }

  joined(row) {
    const doctor = this.store.doctors.get(row.doctorId);
    const patient = this.store.patients.get(row.patientId);
    const doctorUser = this.store.users.get(doctor.userId);
    const patientUser = this.store.users.get(patient.userId);
    return new Appointment({
      ...row,
      doctor: new Doctor({ ...doctor, fullName: doctorUser.fullName }),
      patient: new Patient({ ...patient, fullName: patientUser.fullName, email: patientUser.email }),
    });
  }
}

/** What is saved of an appointment: everything but the doctor and patient read with it. */
function columns(appointment) {
  const { doctor, patient, ...row } = appointment;
  return row;
}

module.exports = { AppointmentRepository };
