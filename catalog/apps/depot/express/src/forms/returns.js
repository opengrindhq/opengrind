const { form, list, text, wholeNumber, yesNo } = require('./fields');

/** `lineId` is the order line's id. */
const returnLineForm = form({
  lineId: wholeNumber({ required: true, id: true }),
  quantity: wholeNumber({ required: true, min: 1 }),
});

const newReturnForm = form({
  orderId: wholeNumber({ required: true, id: true }),
  reason: text({ notBlank: true, max: 200 }),
  lines: list(returnLineForm, { notEmpty: true, max: 20 }),
});

const inspectionForm = form({
  lineId: wholeNumber({ required: true, id: true }),
  resellable: yesNo({ required: true }),
});

/** What the warehouse found in the parcel. A line left out is taken as resellable, and so is a missing body. */
const receiveForm = form({
  lines: list(inspectionForm, { max: 20 }),
});

const rejectForm = form({
  note: text({ notBlank: true, max: 200 }),
});

module.exports = { newReturnForm, receiveForm, rejectForm };
