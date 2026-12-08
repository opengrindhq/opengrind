/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isIdealPermutation(nums) {
    let largestSoFar = -1;
    for (let i = 0; i + 2 < nums.length; i++) {
        largestSoFar = Math.max(largestSoFar, nums[i]);
        // A value two or more places before this one that is bigger means a non-neighbour inversion.
        if (largestSoFar > nums[i + 2]) {
            return false;
        }
    }
    return true;
}
