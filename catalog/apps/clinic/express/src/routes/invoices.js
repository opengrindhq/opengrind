const express = require('express');
const { validate } = require('../forms');
const { createInvoiceForm } = require('../forms/invoices');
const { jsonBody, methodNotAllowed, readBody, wholeNumberParam } = require('./http');

function invoiceRoutes({ invoiceService }) {
  const router = express.Router({ strict: true });
  router.param('id', wholeNumberParam);

  router.route('/')
    .post(jsonBody, async (req, res) => {
      const data = validate(createInvoiceForm, readBody(req));
      res.status(201).json(await invoiceService.create(req.currentUser, data));
    })
    .all(methodNotAllowed('POST'));

  router.route('/mine')
    .get(async (req, res) => {
      res.json(await invoiceService.mine(req.currentUser));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id')
    .get(async (req, res) => {
      res.json(await invoiceService.get(req.currentUser, Number(req.params.id)));
    })
    .all(methodNotAllowed('GET'));

  router.route('/:id/issue')
    .post(async (req, res) => {
      res.json(await invoiceService.issue(Number(req.params.id)));
    })
    .all(methodNotAllowed('POST'));

  router.route('/:id/pay')
    .post(async (req, res) => {
      res.json(await invoiceService.pay(req.currentUser, Number(req.params.id)));
    })
    .all(methodNotAllowed('POST'));

  router.route('/:id/void')
    .post(async (req, res) => {
      res.json(await invoiceService.void(Number(req.params.id)));
    })
    .all(methodNotAllowed('POST'));

  return router;
}

module.exports = { invoiceRoutes };
