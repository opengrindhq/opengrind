const { methodNotAllowed, newRouter, queryDay, queryInt } = require('./http');

/** Figures for the managers (see security/access.js). */
function reportRoutes({ reportService }) {
  const router = newRouter();

  router.route('/sales')
    .get(async (req, res) => {
      const from = queryDay(req, 'from');
      const to = queryDay(req, 'to');
      res.json(await reportService.sales(from, to));
    })
    .all(methodNotAllowed('GET'));

  router.route('/low-stock')
    .get(async (req, res) => {
      res.json(await reportService.lowStock(queryInt(req, 'threshold', 5)));
    })
    .all(methodNotAllowed('GET'));

  return router;
}

module.exports = { reportRoutes };
