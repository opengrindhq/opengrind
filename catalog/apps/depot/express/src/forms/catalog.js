const { form, text, wholeNumber, yesNo } = require('./fields');

const MAX_PRICE_CENTS = 10_000_000;

/** A SKU is three capitals, a dash, three capitals, a dash and two digits. */
const newProductForm = form({
  sku: text({ notBlank: true, pattern: /[A-Z]{3}-[A-Z]{3}-\d{2}/, patternMessage: 'must look like KIT-MUG-01' }),
  name: text({ notBlank: true, max: 120 }),
  categoryId: wholeNumber({ required: true, id: true }),
  priceCents: wholeNumber({ required: true, min: 0, max: MAX_PRICE_CENTS }),
});

const productUpdateForm = form({
  name: text({ notBlank: true, max: 120 }),
  categoryId: wholeNumber({ required: true, id: true }),
  priceCents: wholeNumber({ required: true, min: 0, max: MAX_PRICE_CENTS }),
  active: yesNo({ required: true }),
});

/** A count correction: goods found, broken or lost. `delta` is added to what is on hand; the service refuses 0. */
const adjustmentForm = form({
  productId: wholeNumber({ required: true, id: true }),
  locationId: wholeNumber({ required: true, id: true }),
  delta: wholeNumber({ required: true, min: -10_000, max: 10_000 }),
  reason: text({ notBlank: true, max: 200 }),
});

module.exports = { newProductForm, productUpdateForm, adjustmentForm };
