/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function splitArray(nums, k) {
    let lo = 0, total = 0;
    for (const x of nums) {
        lo = Math.max(lo, x);
        total += x;
    }
    let hi = total;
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
            hi = mid;  // mid works, so every larger cap does too; mid may still be the smallest
        } else {
            lo = mid + 1;  // mid fails, so every smaller cap does too
        }
    }
    return lo;
}
