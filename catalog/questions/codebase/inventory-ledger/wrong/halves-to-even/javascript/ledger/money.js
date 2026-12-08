'use strict';
// Money in the ledger: unit costs as suppliers write them, and amounts in whole cents.
//
// A unit cost is kept in mills, tenths of a cent, so "2.495" is exactly 2495 and floating point never touches it.

const MILLS_PER_DOLLAR = 1000;
const MILLS_PER_CENT = 10;

/** A unit cost the ledger can't read. */
class CostError extends Error {
    constructor(text) {
        super(`not a cost: ${JSON.stringify(text)}`);
        this.name = 'CostError';
    }
}

function allDigits(text) {
    return /^[0-9]+$/.test(text);
}

/**
 * A unit cost in dollars such as "2.495", "0.5" or "12", as whole mills. One to nine digits, then optionally a
 * point and one to three more digits. Nothing else, not even a space.
 */
function parseCost(text) {
    const point = text.indexOf('.');
    const whole = point < 0 ? text : text.slice(0, point);
    const fraction = point < 0 ? '' : text.slice(point + 1);
    if (!allDigits(whole) || whole.length > 9) throw new CostError(text);
    if (point >= 0 && (!allDigits(fraction) || fraction.length > 3)) throw new CostError(text);
    return Number(whole) * MILLS_PER_DOLLAR + Number(fraction.padEnd(3, '0') || '0');
}

/** Mills to the nearest whole cent; half a cent goes up. */
function cents(mills) {
    const exact = mills / MILLS_PER_CENT;
    const down = Math.floor(exact);
    const rest = exact - down;
    if (rest !== 0.5) return Math.round(exact);
    return down % 2 === 0 ? down : down + 1;
}

/** What some units taken from one lot cost, in cents. */
function pieceCost(units, unitMills) {
    return cents(units * unitMills);
}

module.exports = { CostError, parseCost, cents, pieceCost, MILLS_PER_DOLLAR, MILLS_PER_CENT };
