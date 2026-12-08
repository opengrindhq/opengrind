/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number}
 */
function minZeroArray(nums, queries) {
    const n = nums.length;
    const q = queries.length;

    // True when the first k queries can bring every element down to zero.
    const zeroedAfter = (k) => {
        const diff = new Array(n + 1).fill(0);
        for (let idx = 0; idx < k; idx++) {
            const [l, r, val] = queries[idx];
            diff[l] += val;
            diff[r + 1] -= val;
        }
        let total = 0;
        for (let i = 0; i < n; i++) {
            total += diff[i];
            if (total < nums[i]) return false;
        }
        return true;
    };

    // More queries never hurt, so the valid counts start at some point and run to the end.
    if (!zeroedAfter(q)) return -1;
    let lo = 0, hi = q;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (zeroedAfter(mid)) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
