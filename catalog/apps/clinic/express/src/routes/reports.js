const express = require('express');
const { methodNotAllowed, queryDate } = require('./http');

/** The front desk's reports. Every path here is for admins only (see security/access.js). */
function reportRoutes({ reportService }) {
  const router = express.Router({ strict: true });

  router.route('/daily')
    .get(async (req, res) => {
      res.json(await reportService.daily(queryDate(req, 'date')));
    })
    .all(methodNotAllowed('GET'));

  router.route('/missed')
    .get(async (req, res) => {
      res.json(await reportService.missed(queryDate(req, 'from'), queryDate(req, 'to')));
    })
    .all(methodNotAllowed('GET'));

  router.route('/revenue')
    .get(async (req, res) => {
      res.json(await reportService.revenue(queryDate(req, 'from'), queryDate(req, 'to')));
    })
    .all(methodNotAllowed('GET'));

  return router;
}

module.exports = { reportRoutes };
