const { form, list, nested, text, wholeNumber } = require('./fields');

/** One line of a checkout: a product and from 1 to 99 units of it. */
const checkoutLineForm = form({
  productId: wholeNumber({ required: true, id: true }),
  quantity: wholeNumber({ required: true, min: 1, max: 99 }),
});

const shipToForm = form({
  name: text({ notBlank: true, max: 100 }),
  line1: text({ notBlank: true, max: 120 }),
  city: text({ notBlank: true, max: 80 }),
  postalCode: text({ notBlank: true, max: 16 }),
});

/** Up to 20 lines and where to send them. */
const checkoutForm = form({
  lines: list(checkoutLineForm, { notEmpty: true, max: 20 }),
  shipTo: nested(shipToForm, { required: true }),
});

const payForm = form({
  paymentReference: text({ notBlank: true, max: 64 }),
});

const shipForm = form({
  carrier: text({ notBlank: true, max: 40 }),
  trackingCode: text({ notBlank: true, max: 64 }),
});

module.exports = { checkoutForm, payForm, shipForm };
