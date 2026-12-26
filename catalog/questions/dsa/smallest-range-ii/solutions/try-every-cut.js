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
    for (let ups = 1; ups < n; ups++) {
        // The first `ups` numbers go up by k, and the rest go down by k.
        const moved = values.map((v, j) => (j < ups ? v + k : v - k));
        let low = moved[0];
        let high = moved[0];
        for (const v of moved) {
            low = Math.min(low, v);
            high = Math.max(high, v);
        }
        const spread = high - low;
        best = Math.min(best, spread);
    }
    return best;
}
