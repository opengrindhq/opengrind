const express = require('express');
const { validate } = require('../forms');
const { bookingForm, completeForm, noShowForm, rescheduleForm } = require('../forms/appointments');
const { jsonBody, methodNotAllowed, queryInt, readBody, wholeNumberParam } = require('./http');

function appointmentRoutes({ appointmentService, visitOutcomes }) {
  const router = express.Router({ strict: true });
  router.param('id', wholeNumberParam);

  router.route('/')
    .post(jsonBody, async (req, res) => {
      const data = validate(bookingForm, readBody(req));
      res.status(201).json(await appointmentService.book(req.currentUser, data));
    })
    .all(methodNotAllowed('POST'));

  router.route('/mine')
    .get(async (req, res) => {
      const page = queryInt(req, 'page', { fallback: 1, min: 1 });
      const size = queryInt(req, 'size', { fallback: 10, min: 1, max: 50 });
      // The API counts pages from 1; the service counts them from 0.
      res.json(await appointmentService.mine(req.currentUser, page - 1, size));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id')
    .get(async (req, res) => {
      res.json(await appointmentService.get(req.currentUser, Number(req.params.id)));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id/reschedule')
    .post(jsonBody, async (req, res) => {
      const data = validate(rescheduleForm, readBody(req));
      res.json(await appointmentService.reschedule(req.currentUser, Number(req.params.id), data.startsAt));
    })
    .all(methodNotAllowed('POST'));

  router.route('/:id/cancel')
    .post(async (req, res) => {
      res.json(await appointmentService.cancel(req.currentUser, Number(req.params.id)));
    })
    .all(methodNotAllowed('POST'));

  router.route('/:id/complete')
    .post(jsonBody, async (req, res) => {
      const data = validate(completeForm, readBody(req, { optional: true }));
      res.json(await visitOutcomes.complete(req.currentUser, Number(req.params.id), data.note));
    })
    .all(methodNotAllowed('POST'));

  router.route('/:id/no-show')
    .post(jsonBody, async (req, res) => {
      const data = validate(noShowForm, readBody(req, { optional: true }));
      res.json(await visitOutcomes.markNoShow(req.currentUser, Number(req.params.id), data.note, data.chargeFee));
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { appointmentRoutes };
