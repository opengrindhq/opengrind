/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minOrAfterOperations(nums, k) {
    const n = nums.length;
    // Fewest merges that leave every value using only allowed bits; a piece closes as soon as its AND fits.
    const fits = (allowed) => {
        let pieces = 0;
        let cur = -1; // all bits set
        for (const x of nums) {
            cur &= x;
            if ((cur & ~allowed) === 0) {
                pieces++;
                cur = -1;
            }
        }
        if (pieces === 0) return false;
        return n - pieces <= k;
    };
    let ans = 2 ** 30 - 1;
    for (let bit = 29; bit >= 0; bit--) {
        const candidate = ans & ~(1 << bit);
        if (fits(candidate)) ans = candidate;
    }
    return ans;
}
