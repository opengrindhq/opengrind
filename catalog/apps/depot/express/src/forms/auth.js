const { Role } = require('../models');
const { form, oneOf, text } = require('./fields');

const account = {
  email: text({ notBlank: true, max: 120, email: true }),
  password: text({ notBlank: true, min: 8, max: 72 }),
  fullName: text({ notBlank: true, max: 100 }),
};

/** Self sign-up; it always makes a customer. */
const registerForm = form(account);

const loginForm = form({
  email: text({ notBlank: true }),
  password: text({ notBlank: true }),
});

/** An admin making a staff account. The service refuses CUSTOMER. */
const staffForm = form({
  ...account,
  role: oneOf(Object.values(Role), { required: true }),
});

module.exports = { registerForm, loginForm, staffForm };
