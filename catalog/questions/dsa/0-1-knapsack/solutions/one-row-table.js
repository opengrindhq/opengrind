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
        const value = values[i];
        const weight = weights[i];
        // Going down keeps each item to a single use.
        for (let room = capacity; room >= weight; room--) {
            const left = room - weight;
            const leave = best[room];
            const take = value + best[left];
            best[room] = Math.max(leave, take);
        }
    }
    return best[capacity];
}
