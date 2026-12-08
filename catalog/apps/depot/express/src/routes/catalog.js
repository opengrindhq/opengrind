const { validate } = require('../forms');
const { newProductForm, productUpdateForm } = require('../forms/catalog');
const { jsonBody, methodNotAllowed, newRouter, pathId, queryId, queryInt, queryText, readBody } = require('./http');

/** The shop window: categories and products. Reading it needs no sign-in. */
function catalogRoutes({ catalogService }) {
  const router = newRouter();

  router.route('/categories')
    .get(async (req, res) => {
      res.json(await catalogService.listCategories());
    })
    .all(methodNotAllowed('GET'));

  router.route('/products')
    .get(async (req, res) => {
      const category = queryId(req, 'category');
      const q = queryText(req, 'q');
      const page = queryInt(req, 'page', 1);
      const size = queryInt(req, 'size', 20);
      res.json(await catalogService.search(category, q, page, size));
    })
    .post(jsonBody, async (req, res) => {
      const data = validate(newProductForm, readBody(req));
      res.status(201).json(await catalogService.create(data));
    })
    .all(methodNotAllowed('GET', 'POST'));

  router.route('/products/:id')
    .get(async (req, res) => {
      res.json(await catalogService.get(pathId(req)));
    })
    .put(jsonBody, async (req, res) => {
      const id = pathId(req);
      const data = validate(productUpdateForm, readBody(req));
      res.json(await catalogService.update(id, data));
    })
    .all(methodNotAllowed('GET', 'PUT'));

  return router;
}

module.exports = { catalogRoutes };
