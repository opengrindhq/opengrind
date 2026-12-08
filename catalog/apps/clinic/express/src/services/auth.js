const { ApiError } = require('../errors');
const { Patient, Role, User } = require('../models');
const { checkPassword, hashPassword } = require('../security/passwords');
const formats = require('../util/formats');

const BAD_LOGIN = 'invalid email or password';

class AuthService {
  constructor({ users, patients, doctors, tokens, clock, settings }) {
    Object.assign(this, { users, patients, doctors, tokens, clock, settings });
  }

  async register(data) {
    const email = data.email.trim().toLowerCase();
    if (await this.users.emailTaken(email)) throw ApiError.conflict('an account with this email already exists');
    const user = await this.users.insert(new User({
      email, passwordHash: await hashPassword(data.password, this.settings.passwordCost),
      fullName: data.fullName.trim(), role: Role.PATIENT, createdAt: this.clock.now(),
    }));
    const patient = await this.patients.insert(new Patient({
      userId: user.id, dateOfBirth: data.dateOfBirth, phone: data.phone,
    }));
    return profileResponse(user, patient.id, null);
  }

  async login(data) {
    const user = await this.users.byEmail(data.email.trim());
    if (!user || !(await checkPassword(data.password, user.passwordHash))) throw ApiError.unauthorized(BAD_LOGIN);
    const issued = this.tokens.issue(user.id, user.role);
    return { token: issued.token, expiresAt: formats.instant(issued.expiresAt), userId: user.id, role: user.role };
  }

  async profile(userId) {
    const user = await this.users.byId(userId);
    if (!user) throw ApiError.unauthorized('account no longer exists');
    const patient = user.role === Role.PATIENT ? await this.patients.byUserId(userId) : null;
    const doctor = user.role === Role.DOCTOR ? await this.doctors.byUserId(userId) : null;
    return profileResponse(user, patient?.id ?? null, doctor?.id ?? null);
  }
}

/** Who is signed in. `patientId` and `doctorId` are set for those roles only: they are the ids the rest of the API uses. */
function profileResponse(user, patientId, doctorId) {
  return { userId: user.id, email: user.email, fullName: user.fullName, role: user.role, patientId, doctorId };
}

module.exports = { AuthService };
