/**
 * @param {number[]} nums
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function minOperations(nums, x, y) {
    const gap = x - y;  // what a pick takes on top of the y every number loses
    for (let k = 0; ; k++) {
        const base = k * y;  // k operations take this off every number
        let picks = 0;
        for (const v of nums) {
            const rem = v - base;
            if (rem > 0) picks += Math.ceil(rem / gap);  // round up: a leftover of 1 still costs a pick
        }
        if (picks <= k) return k;
    }
}
