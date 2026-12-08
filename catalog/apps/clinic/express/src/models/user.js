const Role = Object.freeze({
  PATIENT: 'PATIENT',
  DOCTOR: 'DOCTOR',
  ADMIN: 'ADMIN',
});

/** Anyone who signs in. Patients sign themselves up; the clinic creates doctors and admins. */
class User {
  constructor({ id = null, email, passwordHash, fullName, role, createdAt }) {
    Object.assign(this, { id, email, passwordHash, fullName, role, createdAt });
  }
}

module.exports = { Role, User };
