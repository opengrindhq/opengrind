const { ApiError } = require('../errors');
const { Role } = require('../models');

/** The signed-in user of the current request, and the patient or doctor record behind them. */
class CurrentUser {
  constructor(principal, { patients, doctors }) {
    this.principalOrNull = principal ?? null;
    this.patients = patients;
    this.doctors = doctors;
  }

  get principal() {
    if (this.principalOrNull === null) throw ApiError.unauthorized('authentication required');
    return this.principalOrNull;
  }

  get userId() {
    return this.principal.userId;
  }

  get role() {
    return this.principal.role;
  }

  get isAdmin() {
    return this.role === Role.ADMIN;
  }

  /** The signed-in patient's record; 403 for anyone who isn't a patient. */
  async patient() {
    if (this.role !== Role.PATIENT) throw ApiError.forbidden('only patients can do this');
    const patient = await this.patients.byUserId(this.userId);
    if (!patient) throw ApiError.forbidden('no patient record for this account');
    return patient;
  }

  /** The signed-in doctor's record; 403 for anyone who isn't a doctor. */
  async doctor() {
    if (this.role !== Role.DOCTOR) throw ApiError.forbidden('only doctors can do this');
    const doctor = await this.doctors.byUserId(this.userId);
    if (!doctor) throw ApiError.forbidden('no doctor record for this account');
    return doctor;
  }

  isPatient(patient) {
    return this.role === Role.PATIENT && patient.userId === this.userId;
  }

  isDoctor(doctor) {
    return this.role === Role.DOCTOR && doctor.userId === this.userId;
  }
}

/** Sets `req.currentUser` for the routes, after authenticate(). */
function attachCurrentUser(repositories) {
  return (req, res, next) => {
    req.currentUser = new CurrentUser(req.principal, repositories);
    next();
  };
}

module.exports = { CurrentUser, attachCurrentUser };
