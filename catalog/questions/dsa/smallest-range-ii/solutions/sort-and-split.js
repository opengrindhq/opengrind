/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function smallestRangeIi(nums, k) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    // Every number moving the same way leaves the spread unchanged.
    const noCut = values[n - 1] - values[0];
    let best = noCut;
    // At every cut the smallest number goes up and the largest goes down.
    const firstUp = values[0] + k;
    const lastDown = values[n - 1] - k;
    for (let ups = 1; ups < n; ups++) {
        // The first `ups` numbers go up by k, and the rest go down by k.
        const lastUp = values[ups - 1] + k;
        const firstDown = values[ups] - k;
        const low = Math.min(firstUp, firstDown);
        const high = Math.max(lastUp, lastDown);
        const spread = high - low;
        best = Math.min(best, spread);
    }
    return best;
}
