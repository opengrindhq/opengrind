/**
 * @param {number[]} values
 * @param {number[]} weights
 * @param {number} capacity
 * @return {number}
 */
function knapsackMaxValue(values, weights, capacity) {
    // Try every subset of items, and keep the most value among the subsets that fit.
    const n = values.length;
    let best = 0;
    for (let mask = 0; mask < 2 ** n; mask++) {
        // Bit i of mask says whether item i is taken.
        const taken = [];
        let total_weight = 0;
        let total_value = 0;
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                taken.push(values[i]);
                total_weight += weights[i];
                total_value += values[i];
            }
        }
        if (total_weight <= capacity && total_value > best) {
            best = total_value;
        }
    }
    return best;
}
