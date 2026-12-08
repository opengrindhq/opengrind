/**
 * @param {number[]} values
 * @param {number[]} weights
 * @param {number} capacity
 * @return {number}
 */
function knapsackMaxValue(values, weights, capacity) {
    // best[room] is the most value that fits in `room` weight, using the items seen so far.
    const best = new Array(capacity + 1).fill(0);
    for (let i = 0; i < values.length; i++) {
        // Going down keeps each item to a single use.
        for (let room = capacity; room >= weights[i]; room--) {
            best[room] = Math.max(best[room], best[room - weights[i]] + values[i]);
        }
    }
    return best[capacity];
}
