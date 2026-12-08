/**
 * @param {number[]} values
 * @param {number[]} weights
 * @param {number} capacity
 * @return {number}
 */
function fractionalKnapsack(values, weights, capacity) {
    const order = values.map((_, i) => i);
    // Highest value per unit of weight first: each unit of room goes to the best item still left.
    order.sort((a, b) => values[b] / weights[b] - values[a] / weights[a]);
    let total = 0, left = capacity;
    for (const i of order) {
        if (left === 0) break;
        const take = Math.min(weights[i], left);
        total += values[i] * take / weights[i];
        left -= take;
    }
    return Math.round(total * 1e6) / 1e6;
}
