/**
 * @param {number[]} values
 * @param {number[]} weights
 * @param {number} capacity
 * @return {number}
 */
function fractionalKnapsack(values, weights, capacity) {
    const rates = values.map((v, i) => v / weights[i]);
    const unused = values.map((_, i) => i);
    let total = 0, filled = 0;
    while (unused.length > 0 && filled < capacity) {
        let at = 0;
        for (let k = 1; k < unused.length; k++) {
            if (rates[unused[k]] > rates[unused[at]]) at = k;
        }
        const best = unused[at];
        unused.splice(at, 1);
        const room = capacity - filled;
        const take = Math.min(weights[best], room);
        const gain = values[best] * take / weights[best];
        total += gain;
        filled += take;
    }
    return Math.round(total * 1e6) / 1e6;
}
