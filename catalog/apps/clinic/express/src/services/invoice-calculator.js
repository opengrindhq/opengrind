// The clinic's billing rule, in one place:
//
// 1. each line is quantity times unit price; the subtotal is the sum of the lines;
// 2. the discount is the discount percent of the subtotal;
// 3. the insurer pays its cover percent of what is left after the discount;
// 4. the patient pays the rest.
//
// Every step is rounded half up to the cent (see util/money.js). Amounts are in cents.
const money = require('../util/money');

/** The totals of `lines` ({description, quantity, unitPrice}): {lineAmounts, subtotal, discount, insuranceShare, patientDue}. */
function calculate(lines, discountPercent, coverPercent) {
  if (!(discountPercent >= 0 && discountPercent <= 100) || !(coverPercent >= 0 && coverPercent <= 100)) {
    throw new RangeError('percentages must be between 0 and 100');
  }
  const lineAmounts = lines.map((line) => money.times(line.unitPrice, line.quantity));
  const subtotal = money.total(lineAmounts);
  const discount = money.percentOf(subtotal, discountPercent);
  const afterDiscount = subtotal - discount;
  const insuranceShare = money.percentOf(afterDiscount, coverPercent);
  const patientDue = afterDiscount - insuranceShare;
  return { lineAmounts, subtotal, discount, insuranceShare, patientDue };
}

module.exports = { calculate };
