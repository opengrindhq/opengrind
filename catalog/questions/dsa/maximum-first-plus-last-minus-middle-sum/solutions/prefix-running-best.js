/**
 * @param {number[]} nums
 * @return {number}
 */
function bestEndsMinusMiddle(nums) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0); // prefix[j] is the sum of everything before position j
    for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];
    // The first element alone, which is also the first start to carry.
    let best = nums[0];
    let bestStart = nums[0] + prefix[1];
    for (let j = 1; j < n; j++) {
        const brings = bestStart - prefix[j]; // the carried start, minus the middle
        const value = Math.max(nums[j], brings + nums[j]); // alone, or with the carried start
        best = Math.max(best, value);
        const startValue = nums[j] + prefix[j + 1];
        bestStart = Math.max(bestStart, startValue); // only after scoring, so no element pairs with itself
    }
    return best;
}
