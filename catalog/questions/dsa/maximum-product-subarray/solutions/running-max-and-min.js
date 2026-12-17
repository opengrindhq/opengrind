/**
 * @param {number[]} nums
 * @return {number}
 */
function maxProduct(nums) {
    let largest = nums[0], smallest = nums[0], best = nums[0];
    for (let i = 1; i < nums.length; i++) {
        const x = nums[i];
        // A run ending here is x alone, or a run that ended just before, times x.
        const fromLargest = largest * x;
        const fromSmallest = smallest * x;
        // A negative x turns the smallest product into the largest, so both are kept.
        largest = Math.max(x, fromLargest, fromSmallest);
        smallest = Math.min(x, fromLargest, fromSmallest);
        best = Math.max(best, largest);
    }
    return best;
}
