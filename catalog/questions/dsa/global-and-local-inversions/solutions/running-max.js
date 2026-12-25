/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isIdealPermutation(nums) {
    let largestSoFar = -1;
    for (let i = 0; i + 2 < nums.length; i++) {
        largestSoFar = Math.max(largestSoFar, nums[i]);
        const later = nums[i + 2];
        // Every value up to i is at least two places before `later`, so a bigger one there is
        // out of order with it and is not its neighbour.
        if (largestSoFar > later) {
            return false;
        }
    }
    return true;
}
