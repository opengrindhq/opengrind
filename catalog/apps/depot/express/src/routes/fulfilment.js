const { validate } = require('../forms');
const { shipForm } = require('../forms/orders');
const { jsonBody, methodNotAllowed, newRouter, pathId, readBody } = require('./http');

/** The warehouse floor. Every path here is for pickers, managers and admins (see security/access.js). */
function fulfilmentRoutes({ fulfilmentService }) {
  const router = newRouter();

  router.route('/picking/queue')
    .get(async (req, res) => {
      res.json(await fulfilmentService.queue());
    })
    .all(methodNotAllowed('GET'));

  router.route('/orders/:id/pick')
    .post(async (req, res) => {
      res.json(await fulfilmentService.pick(req.currentUser, pathId(req)));
    })
    .all(methodNotAllowed('POST'));

  router.route('/orders/:id/ship')
    .post(jsonBody, async (req, res) => {
      const id = pathId(req);
      const data = validate(shipForm, readBody(req));
      res.json(await fulfilmentService.ship(id, data));
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { fulfilmentRoutes };
