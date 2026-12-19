/**
 * @param {number[]} nums
 * @return {boolean}
 */
function containsDuplicate(nums) {
    const seen = new Set(); // every value passed so far
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        if (seen.has(x)) {
            return true;
        }
        seen.add(x);
    }
    return false;
}
