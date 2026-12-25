/**
 * @param {number[]} nums
 * @return {number}
 */
function getMaxLen(nums) {
    let best = 0;
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let negatives = 0;
        for (let end = start; end < n; end++) {
            // A run through a zero has product 0, and so has every longer one.
            if (nums[end] === 0) break;
            if (nums[end] < 0) negatives++;
            const length = end - start + 1;
            const odd = negatives % 2;
            // An even count of negatives makes the product positive.
            if (odd === 0) best = Math.max(best, length);
        }
    }
    return best;
}
