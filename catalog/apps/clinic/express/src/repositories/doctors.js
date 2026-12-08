const { Doctor, WorkingHours } = require('../models');

const byTimetable = (a, b) => a.dayOfWeek - b.dayOfWeek || a.startTime - b.startTime;

class DoctorRepository {
  constructor(store) {
    this.store = store;
  }

  /** A doctor with their name and their weekly hours. */
  async byId(id) {
    const row = this.store.doctors.get(id);
    return row && this.withHours(row);
  }

  async byUserId(userId) {
    const row = this.store.doctors.find((d) => d.userId === userId);
    return row && this.withName(row);
  }

  /** Every doctor, or those of one specialty (case doesn't matter), by name. */
  async search(specialty) {
    const wanted = specialty == null ? null : specialty.toLowerCase();
    return this.store.doctors
      .where((d) => wanted === null || d.specialty.toLowerCase() === wanted)
      .map((row) => this.withHours(row))
      .sort((a, b) => (a.fullName < b.fullName ? -1 : a.fullName > b.fullName ? 1 : a.id - b.id));
  }

  async hoursOn(doctorId, dayOfWeek) {
    return this.store.workingHours
      .where((h) => h.doctorId === doctorId && h.dayOfWeek === dayOfWeek)
      .sort(byTimetable)
      .map((row) => new WorkingHours(row));
  }

  async insert(doctor) {
    const { workingHours, fullName, ...row } = doctor;
    return this.withName(this.store.doctors.insert(row));
  }

  async insertHours(hours) {
    return new WorkingHours(this.store.workingHours.insert(hours));
  }

  /** Replaces the doctor's whole timetable. */
  async replaceHours(doctorId, blocks) {
    this.store.workingHours.deleteWhere((h) => h.doctorId === doctorId);
    for (const block of blocks) this.store.workingHours.insert({ ...block, doctorId });
  }

  withName(row) {
    return new Doctor({ ...row, fullName: this.store.users.get(row.userId).fullName });
  }

  withHours(row) {
    const doctor = this.withName(row);
    doctor.workingHours = this.store.workingHours
      .where((h) => h.doctorId === row.id)
      .sort(byTimetable)
      .map((h) => new WorkingHours(h));
    return doctor;
  }
}

module.exports = { DoctorRepository };
