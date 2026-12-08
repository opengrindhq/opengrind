/**
 * @param {number[]} nums
 * @return {number}
 */
function maxIncreasingProduct(nums) {
    let best = nums[0], maxHere = nums[0], minHere = nums[0];
    for (let i = 1; i < nums.length; i++) {
        const x = nums[i];
        if (nums[i] > nums[i - 1]) {
            const a = x, b = maxHere * x, c = minHere * x;
            maxHere = Math.max(a, b, c);
            minHere = Math.min(a, b, c);
        } else {
            maxHere = minHere = x;
        }
        best = Math.max(best, maxHere);
    }
    return best;
}
