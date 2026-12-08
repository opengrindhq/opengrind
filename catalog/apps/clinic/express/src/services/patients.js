const { ApiError } = require('../errors');
const { AppointmentStatus, Role } = require('../models');
const formats = require('../util/formats');

class PatientService {
  constructor({ patients, appointments, clinicTime }) {
    Object.assign(this, { patients, appointments, clinicTime });
  }

  async get(actor, patientId) {
    const patient = await this.find(patientId);
    requireStaffOrSelf(actor, patient);
    return toResponse(patient);
  }

  /** How a patient has kept their appointments: for the doctors, the desk and the patient. */
  async attendance(actor, patientId) {
    const patient = await this.find(patientId);
    requireStaffOrSelf(actor, patient);
    return {
      patientId: patient.id,
      completed: await this.appointments.countForPatient(patient.id, AppointmentStatus.COMPLETED),
      noShows: await this.appointments.countForPatient(patient.id, AppointmentStatus.NO_SHOW),
      lateCancellations: await this.appointments.countLateCancellations(patient.id),
      upcoming: await this.appointments.countBookedFrom(patient.id, this.clinicTime.now()),
    };
  }

  async setInsurance(patientId, data) {
    const patient = await this.find(patientId);
    const insurer = data.insurer && data.insurer.trim() ? data.insurer.trim() : null;
    patient.setInsurance(insurer, data.coverPercent);
    return toResponse(await this.patients.save(patient));
  }

  async find(patientId) {
    const patient = await this.patients.byId(patientId);
    if (!patient) throw ApiError.notFound('patient', patientId);
    return patient;
  }
}

function requireStaffOrSelf(actor, patient) {
  if (actor.isAdmin || actor.role === Role.DOCTOR || actor.isPatient(patient)) return;
  throw ApiError.forbidden('not your record');
}

function toResponse(p) {
  return {
    id: p.id, fullName: p.fullName, email: p.email, dateOfBirth: formats.day(p.dateOfBirth), phone: p.phone,
    insurer: p.insurer, insuranceCoverPercent: p.insuranceCoverPercent,
  };
}

module.exports = { PatientService };
