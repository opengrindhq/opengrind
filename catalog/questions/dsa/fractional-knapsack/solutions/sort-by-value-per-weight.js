/**
 * @param {number[]} values
 * @param {number[]} weights
 * @param {number} capacity
 * @return {number}
 */
function fractionalKnapsack(values, weights, capacity) {
    // Highest value per unit of weight first: each unit of room goes to the best item still left.
    const rates = values.map((v, i) => v / weights[i]);
    const order = values.map((_, i) => i);
    order.sort((a, b) => rates[b] - rates[a]);
    let total = 0, filled = 0;
    for (const i of order) {
        const room = capacity - filled;
        if (room === 0) break;
        const take = Math.min(weights[i], room);
        const gain = values[i] * take / weights[i];
        total += gain;
        filled += take;
    }
    return Math.round(total * 1e6) / 1e6;
}
