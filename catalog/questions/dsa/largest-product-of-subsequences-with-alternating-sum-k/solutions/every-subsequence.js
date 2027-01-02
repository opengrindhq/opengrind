/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} limit
 * @return {number}
 */
function maxProduct(nums, k, limit) {
    let best = -1;

    function extend(start, sign, total, product) {
        // One subsequence: its alternating sum, its product, and the sign of the number that comes next.
        const fits = start > 0 && total === k && product <= limit; // start is 0 only when nothing is taken
        if (fits) best = Math.max(best, product);
        for (let i = start; i < nums.length; i++) {
            const change = sign * nums[i];
            // Any product over the limit is kept as limit + 1. Times 0 it is still 0.
            extend(i + 1, -sign, total + change, Math.min(product * nums[i], limit + 1));
        }
    }

    extend(0, 1, 0, 1);
    return best;
}
