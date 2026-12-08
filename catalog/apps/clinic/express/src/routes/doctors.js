const express = require('express');
const { validate } = require('../forms');
const { workingHoursForm } = require('../forms/doctors');
const { jsonBody, methodNotAllowed, queryDate, readBody, wholeNumberParam } = require('./http');

function doctorRoutes({ doctorService }) {
  const router = express.Router({ strict: true });
  router.param('id', wholeNumberParam);

  router.route('/')
    .get(async (req, res) => {
      const specialty = typeof req.query.specialty === 'string' ? req.query.specialty : null;
      res.json(await doctorService.list(specialty));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id')
    .get(async (req, res) => {
      res.json(await doctorService.get(Number(req.params.id)));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id/slots')
    .get(async (req, res) => {
      res.json(await doctorService.freeSlots(Number(req.params.id), queryDate(req, 'date')));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id/appointments')
    .get(async (req, res) => {
      res.json(await doctorService.dayList(req.currentUser, Number(req.params.id), queryDate(req, 'date')));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id/hours')
    .put(jsonBody, async (req, res) => {
      const data = validate(workingHoursForm, readBody(req));
      res.json(await doctorService.replaceHours(req.currentUser, Number(req.params.id), data));
    })
    .all(methodNotAllowed('PUT'));

  return router;
}

module.exports = { doctorRoutes };
