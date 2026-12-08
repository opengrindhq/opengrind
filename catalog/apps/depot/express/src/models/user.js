/**
 * CUSTOMER shops; PICKER works the warehouse floor; MANAGER runs the warehouse (stock, returns, reports); ADMIN
 * manages accounts and can do everything a manager can.
 */
const Role = Object.freeze({
  CUSTOMER: 'CUSTOMER',
  PICKER: 'PICKER',
  MANAGER: 'MANAGER',
  ADMIN: 'ADMIN',
});

/** Pickers, managers and admins. */
const STAFF = Object.freeze([Role.PICKER, Role.MANAGER, Role.ADMIN]);
/** Managers and admins. */
const MANAGERS = Object.freeze([Role.MANAGER, Role.ADMIN]);

/** An account: a customer or a member of staff. Emails are stored in lower case. */
class User {
  constructor({ id = null, email, passwordHash, fullName, role, createdAt }) {
    Object.assign(this, { id, email, passwordHash, fullName, role, createdAt });
  }
}

module.exports = { Role, STAFF, MANAGERS, User };
