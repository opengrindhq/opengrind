const { amount, form, list, text, wholeNumber } = require('./fields');

const lineForm = form({
  description: text({ blankOk: false, maxLength: 120 }),
  quantity: wholeNumber({ fallback: 0, min: 1, max: 100 }),
  unitPrice: amount({ min: '0.00' }),
});

/** A draft invoice for a completed visit: 1 to 20 lines, each a lineForm, and a discount of 0 to 50 percent. */
const createInvoiceForm = form({
  appointmentId: wholeNumber(),
  lines: list({ minItems: 1, maxItems: 20, item: lineForm }),
  discountPercent: wholeNumber({ fallback: 0, min: 0, max: 50 }),
});

module.exports = { createInvoiceForm };
