const express = require('express');
const { validate } = require('../forms');
const { loginForm, registerForm } = require('../forms/auth');
const { jsonBody, methodNotAllowed, readBody } = require('./http');

/** Signing up and in, under /api/auth, and who is signed in, /api/me. */
function authRoutes({ authService, clinicTime }) {
  const router = express.Router({ strict: true });
  const register = registerForm(clinicTime);

  router.route('/auth/register')
    .post(jsonBody, async (req, res) => {
      const data = validate(register, readBody(req));
      res.status(201).json(await authService.register(data));
    })
    .all(methodNotAllowed('POST'));

  router.route('/auth/login')
    .post(jsonBody, async (req, res) => {
      const data = validate(loginForm, readBody(req));
      res.json(await authService.login(data));
    })
    .all(methodNotAllowed('POST'));

  router.route('/me')
    .get(async (req, res) => {
      res.json(await authService.profile(req.currentUser.userId));
    })
    .all(methodNotAllowed('GET'));

  return router;
}

module.exports = { authRoutes };
