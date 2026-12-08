const express = require('express');
const { methodNotAllowed, wholeNumberParam } = require('./http');

function patientRoutes({ patientService }) {
  const router = express.Router({ strict: true });
  router.param('id', wholeNumberParam);

  router.route('/:id')
    .get(async (req, res) => {
      res.json(await patientService.get(req.currentUser, Number(req.params.id)));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id/attendance')
    .get(async (req, res) => {
      res.json(await patientService.attendance(req.currentUser, Number(req.params.id)));
    })
    .all(methodNotAllowed('GET'));

  return router;
}

module.exports = { patientRoutes };
