/**
 * @param {number[]} price
 * @param {number[][]} special
 * @param {number[]} needs
 * @return {number}
 */
function shoppingOffers(price, special, needs) {
    const n = price.length;

    // Least total for exactly the pieces in `left`.
    const cheapest = (left) => {
        let singly = 0;
        for (let i = 0; i < n; i++) singly += price[i] * left[i];
        let best = singly;
        for (const offer of special) {
            if (left.every((c, i) => c >= offer[i])) {
                const rest = left.map((c, i) => c - offer[i]);
                const after = cheapest(rest);  // what the pieces still needed cost
                const total = offer[n] + after;
                best = Math.min(best, total);
            }
        }
        return best;
    };

    const result = cheapest(needs);
    return result;
}
