/**
 * @param {number[]} nums
 * @return {number}
 */
function bestEndsMinusMiddle(nums) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];
    let best = -Infinity;
    let bestStart = -Infinity;
    for (let j = 0; j < n; j++) {
        const candidate = Math.max(nums[j], nums[j] - prefix[j] + bestStart);
        best = Math.max(best, candidate);
        bestStart = Math.max(bestStart, nums[j] + prefix[j + 1]);
    }
    return best;
}
