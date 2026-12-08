const { validate } = require('../forms');
const { adjustmentForm } = require('../forms/catalog');
const { jsonBody, methodNotAllowed, newRouter, queryId, readBody } = require('./http');

/** Shelves and the stock on them. Staff only; adjustments are for managers (see security/access.js). */
function stockRoutes({ stockService }) {
  const router = newRouter();

  router.route('/locations')
    .get(async (req, res) => {
      res.json(await stockService.listLocations());
    })
    .all(methodNotAllowed('GET'));

  router.route('/stock')
    .get(async (req, res) => {
      res.json(await stockService.listing(queryId(req, 'productId')));
    })
    .all(methodNotAllowed('GET'));

  router.route('/stock/adjustments')
    .post(jsonBody, async (req, res) => {
      const data = validate(adjustmentForm, readBody(req));
      res.status(201).json(await stockService.adjust(data));
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { stockRoutes };
