const { Patient } = require('../models');

class PatientRepository {
  constructor(store) {
    this.store = store;
  }

  /** A patient with their name and email. */
  async byId(id) {
    const row = this.store.patients.get(id);
    return row && this.withUser(row);
  }

  async byUserId(userId) {
    const row = this.store.patients.find((p) => p.userId === userId);
    return row && this.withUser(row);
  }

  async insert(patient) {
    const { fullName, email, ...row } = patient;
    return this.withUser(this.store.patients.insert(row));
  }

  async save(patient) {
    const { fullName, email, ...row } = patient;
    return this.withUser(this.store.patients.update(row));
  }

  withUser(row) {
    const user = this.store.users.get(row.userId);
    return new Patient({ ...row, fullName: user.fullName, email: user.email });
  }
}

module.exports = { PatientRepository };
