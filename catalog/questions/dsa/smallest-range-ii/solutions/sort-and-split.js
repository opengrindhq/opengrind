/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function smallestRangeIi(nums, k) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    let best = values[n - 1] - values[0];
    for (let i = 0; i + 1 < n; i++) {
        const low = Math.min(values[0] + k, values[i + 1] - k);
        const high = Math.max(values[i] + k, values[n - 1] - k);
        best = Math.min(best, high - low);
    }
    return best;
}
