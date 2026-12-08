const { ApiError } = require('../errors');
const { MANAGERS, Role } = require('../models');

/** The signed-in user of the current request. */
class CurrentUser {
  constructor(principal) {
    this.principalOrNull = principal ?? null;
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

  /** A picker, a manager or an admin. */
  get isStaff() {
    return this.role !== Role.CUSTOMER;
  }

  /** A manager or an admin. */
  get isManager() {
    return MANAGERS.includes(this.role);
  }

  /** Whether the order is the signed-in customer's own. */
  owns(order) {
    return this.role === Role.CUSTOMER && order.customerId === this.userId;
  }

  /** The signed-in customer's id; 403 for anyone who isn't a customer. */
  customerId() {
    if (this.role !== Role.CUSTOMER) throw ApiError.forbidden('only customers can do this');
    return this.userId;
  }
}

/** Sets `req.currentUser` for the routes, after authenticate(). */
function attachCurrentUser() {
  return (req, res, next) => {
    req.currentUser = new CurrentUser(req.principal);
    next();
  };
}

module.exports = { CurrentUser, attachCurrentUser };
