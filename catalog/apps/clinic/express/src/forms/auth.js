const { FieldError, date, form, text } = require('./fields');

/** Self sign-up; it always makes a patient. Doctors and admins are created by the clinic. */
function registerForm(clinicTime) {
  return form({
    email: text({ blankOk: false, maxLength: 120, email: true }),
    password: text({ blankOk: false, minLength: 8, maxLength: 72 }),
    fullName: text({ blankOk: false, maxLength: 120 }),
    dateOfBirth: date({ optional: true }),
    phone: text({ pattern: /[0-9 +()-]{6,32}/, patternMessage: 'must be a phone number' }),
  }, {
    check(data) {
      if (data.dateOfBirth !== null && data.dateOfBirth >= clinicTime.today()) {
        throw Object.assign(new FieldError('must be a past date'), { field: 'dateOfBirth' });
      }
    },
  });
}

const loginForm = form({
  email: text({ blankOk: false }),
  password: text({ blankOk: false }),
});

module.exports = { registerForm, loginForm };
