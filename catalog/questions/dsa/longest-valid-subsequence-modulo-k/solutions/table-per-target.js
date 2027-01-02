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
            const partner = (((target - m) % k) + k) % k; // the remainder the value before v must leave
            const before = ends[partner]; // 0 when no such value has come yet, so v starts alone
            const length = before + 1;
            const kept = ends[m];
            if (length > kept) ends[m] = length;
        }
        best = Math.max(best, ...ends);
    }
    return best;
}
