const { ApiError } = require('../errors');
const { Role, User } = require('../models');
const { checkPassword, hashPassword } = require('../security/passwords');
const formats = require('../util/formats');

const BAD_LOGIN = 'invalid email or password';

/** Sign-up, sign-in and accounts. */
class AuthService {
  constructor({ users, tokens, clock, settings }) {
    Object.assign(this, { users, tokens, clock, settings });
  }

  /** A customer signing up. Staff accounts are made by an admin. */
  async register(data) {
    return profile(await this.create(data.email, data.password, data.fullName, Role.CUSTOMER));
  }

  async createStaff(data) {
    if (data.role === Role.CUSTOMER) throw ApiError.badRequest('role: customers sign up for themselves');
    return profile(await this.create(data.email, data.password, data.fullName, data.role));
  }

  async login(data) {
    const user = await this.users.byEmail(normalise(data.email));
    if (!user || !(await checkPassword(data.password, user.passwordHash))) throw ApiError.unauthorized(BAD_LOGIN);
    const issued = this.tokens.issue(user.id, user.role);
    return { token: issued.token, expiresAt: formats.instant(issued.expiresAt), userId: user.id, role: user.role };
  }

  async me(userId) {
    const user = await this.users.byId(userId);
    if (!user) throw ApiError.unauthorized('authentication required');
    return profile(user);
  }

  async create(email, password, fullName, role) {
    const normalised = normalise(email);
    if (await this.users.emailTaken(normalised)) throw ApiError.conflict('an account with this email already exists');
    return this.users.insert(new User({
      email: normalised, passwordHash: await hashPassword(password, this.settings.passwordCost),
      fullName: fullName.trim(), role, createdAt: this.clock.now(),
    }));
  }
}

function normalise(email) {
  return email.trim().toLowerCase();
}

function profile(user) {
  return { userId: user.id, email: user.email, fullName: user.fullName, role: user.role };
}

module.exports = { AuthService };
