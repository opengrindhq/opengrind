const { validate } = require('../forms');
const { staffForm } = require('../forms/auth');
const { jsonBody, methodNotAllowed, newRouter, readBody } = require('./http');

/** Admins only (see security/access.js). */
function adminRoutes({ authService, releaseJob }) {
  const router = newRouter();

  router.route('/users')
    .post(jsonBody, async (req, res) => {
      const data = validate(staffForm, readBody(req));
      res.status(201).json(await authService.createStaff(data));
    })
    .all(methodNotAllowed('POST'));

  /** Runs the reservation release job now instead of waiting for its timer. */
  router.route('/reservations/release')
    .post(async (req, res) => {
      res.json({ released: await releaseJob.releaseExpired() });
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { adminRoutes };
