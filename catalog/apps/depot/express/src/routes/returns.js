const { validate } = require('../forms');
const { newReturnForm, receiveForm, rejectForm } = require('../forms/returns');
const { ReturnStatus } = require('../models');
const { jsonBody, methodNotAllowed, newRouter, pathId, queryChoice, queryInt, readBody } = require('./http');

/** Customers sending goods back; managers receiving or rejecting them. */
function returnRoutes({ returnService }) {
  const router = newRouter();

  router.route('/returns')
    .post(jsonBody, async (req, res) => {
      const data = validate(newReturnForm, readBody(req));
      res.status(201).json(await returnService.request(req.currentUser, data));
    })
    .get(async (req, res) => {
      const status = queryChoice(req, 'status', Object.values(ReturnStatus));
      const page = queryInt(req, 'page', 1);
      const size = queryInt(req, 'size', 20);
      res.json(await returnService.list(status, page, size));
    })
    .all(methodNotAllowed('GET', 'POST'));

  router.route('/returns/:id')
    .get(async (req, res) => {
      res.json(await returnService.get(req.currentUser, pathId(req)));
    })
    .all(methodNotAllowed('GET'));

  router.route('/returns/:id/receive')
    .post(jsonBody, async (req, res) => {
      const id = pathId(req);
      const body = readBody(req, { optional: true });
      res.json(await returnService.receive(id, body === null ? null : validate(receiveForm, body)));
    })
    .all(methodNotAllowed('POST'));

  router.route('/returns/:id/reject')
    .post(jsonBody, async (req, res) => {
      const id = pathId(req);
      const data = validate(rejectForm, readBody(req));
      res.json(await returnService.reject(id, data));
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { returnRoutes };
