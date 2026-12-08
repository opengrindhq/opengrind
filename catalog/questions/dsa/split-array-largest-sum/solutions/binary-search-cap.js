/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function splitArray(nums, k) {
    let lo = 0, hi = 0;
    for (const x of nums) {
        lo = Math.max(lo, x);
        hi += x;
    }
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        // Count the parts needed when no part may go above mid.
        let parts = 1, current = 0;
        for (const x of nums) {
            if (current + x > mid) {
                parts++;
                current = x;
            } else {
                current += x;
            }
        }
        if (parts <= k) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
