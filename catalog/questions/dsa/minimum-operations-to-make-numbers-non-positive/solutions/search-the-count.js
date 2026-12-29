/**
 * @param {number[]} nums
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minOperations(nums, x, y) {
    const gap = x - y;  // what a pick takes on top of the y every number loses
    const enough = (k) => {
        let picks = 0;
        for (const v of nums) {
            const rem = v - k * y;
            if (rem > 0) {
                picks += Math.ceil(rem / gap);  // round up: a leftover of 1 still costs a pick
                if (picks > k) return false;
            }
        }
        return true;
    };
    let lo = 0, hi = 0;
    for (const v of nums) hi += v;  // a pick takes at least 1, so this many operations always work
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (enough(mid)) hi = mid;  // every larger count works too; mid may still be the smallest
        else lo = mid + 1;  // every smaller count fails too
    }
    return lo;
}
