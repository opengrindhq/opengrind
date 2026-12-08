const { validate } = require('../forms');
const { checkoutForm, payForm } = require('../forms/orders');
const { OrderStatus } = require('../models');
const { jsonBody, methodNotAllowed, newRouter, pathId, queryChoice, queryInt, readBody } = require('./http');

/** Placing, reading, paying for and cancelling orders. Picking and shipping are in routes/fulfilment.js. */
function orderRoutes({ checkoutService, orderService }) {
  const router = newRouter();

  router.route('/orders')
    .post(jsonBody, async (req, res) => {
      const data = validate(checkoutForm, readBody(req));
      res.status(201).json(await checkoutService.checkout(req.currentUser.customerId(), data));
    })
    .get(async (req, res) => {
      const status = queryChoice(req, 'status', Object.values(OrderStatus));
      const page = queryInt(req, 'page', 1);
      const size = queryInt(req, 'size', 20);
      res.json(await orderService.list(status, page, size));
    })
    .all(methodNotAllowed('GET', 'POST'));

  router.route('/orders/mine')
    .get(async (req, res) => {
      const page = queryInt(req, 'page', 1);
      const size = queryInt(req, 'size', 10);
      res.json(await orderService.mine(req.currentUser, page, size));
    })
    .all(methodNotAllowed('GET'));

  router.route('/orders/:id')
    .get(async (req, res) => {
      res.json(await orderService.get(req.currentUser, pathId(req)));
    })
    .all(methodNotAllowed('GET'));

  router.route('/orders/:id/pay')
    .post(jsonBody, async (req, res) => {
      const id = pathId(req);
      const data = validate(payForm, readBody(req));
      res.json(await orderService.pay(req.currentUser, id, data));
    })
    .all(methodNotAllowed('POST'));

  router.route('/orders/:id/cancel')
    .post(async (req, res) => {
      res.json(await orderService.cancel(req.currentUser, pathId(req)));
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { orderRoutes };
