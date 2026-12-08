/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximumLength(nums, k) {
    let best = 0;
    for (let target = 0; target < k; target++) {
        // ends[m]: the longest valid subsequence with this target whose last value leaves remainder m.
        const ends = new Array(k).fill(0);
        for (const v of nums) {
            const m = v % k;
            const length = ends[(((target - m) % k) + k) % k] + 1;
            ends[m] = Math.max(ends[m], length);
        }
        best = Math.max(best, ...ends);
    }
    return best;
}
