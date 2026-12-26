/**
 * @param {number[]} cost
 * @param {number} w
 * @return {number}
 */
function minOrangeCost(cost, w) {
    // The lowest price for exactly `left` kg, or -1 if it can't be bought.
    function cheapestFor(left) {
        if (left === 0) return 0;
        let best = -1;
        for (let i = 0; i < cost.length; i++) {
            const price = cost[i];
            const size = i + 1;
            if (price === -1 || size > left) continue;
            const rest = left - size;  // the kg still to buy after this packet
            const restPrice = cheapestFor(rest);
            if (restPrice === -1) continue;
            const total = restPrice + price;
            if (best === -1 || total < best) best = total;
        }
        return best;
    }
    const result = cheapestFor(w);
    return result;
}
