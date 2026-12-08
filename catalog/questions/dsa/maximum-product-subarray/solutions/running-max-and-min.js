/**
 * @param {number[]} nums
 * @return {number}
 */
function maxProduct(nums) {
    let largest = nums[0], smallest = nums[0], best = nums[0];
    for (let i = 1; i < nums.length; i++) {
        const x = nums[i];
        const candidates = [x, largest * x, smallest * x];
        // A negative value swaps the roles of the largest and smallest running products.
        largest = Math.max(...candidates);
        smallest = Math.min(...candidates);
        best = Math.max(best, largest);
    }
    return best;
}
