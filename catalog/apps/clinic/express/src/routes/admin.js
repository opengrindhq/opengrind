const express = require('express');
const { validate } = require('../forms');
const { insuranceForm } = require('../forms/patients');
const { jsonBody, methodNotAllowed, readBody, wholeNumberParam } = require('./http');

/** The front desk's tools. Every path here is for admins only (see security/access.js). */
function adminRoutes({ patientService, reminders }) {
  const router = express.Router({ strict: true });
  router.param('id', wholeNumberParam);

  router.route('/patients/:id/insurance')
    .put(jsonBody, async (req, res) => {
      const data = validate(insuranceForm, readBody(req));
      res.json(await patientService.setInsurance(Number(req.params.id), data));
    })
    .all(methodNotAllowed('PUT'));

  router.route('/reminders/run')
    .post(async (req, res) => {
      res.json({ sent: await reminders.sendDueReminders() });
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { adminRoutes };
