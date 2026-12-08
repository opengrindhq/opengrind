'use strict';
// Discount codes, and what an amount comes to after one.

class DiscountCodes {
    constructor() {
        this._percent = new Map(); // code -> percent off, 1 to 100
    }

    /** Adds a code, or changes the percent of one already added. A blank code or a percent outside 1 to 100 is ignored. */
    add(code, percent) {
        if (code === '' || percent < 1 || percent > 100) return;
        this._percent.set(code, percent);
    }

    /** The code's percent off, or 0 for no code or one we don't know. */
    percentFor(code) {
        return this._percent.get(code) ?? 0;
    }

    /** An amount in cents after the code's discount. The discount is rounded down to a whole cent. */
    apply(code, amount) {
        return amount - Math.floor((amount * this.percentFor(code)) / 100);
    }
}

module.exports = { DiscountCodes };
