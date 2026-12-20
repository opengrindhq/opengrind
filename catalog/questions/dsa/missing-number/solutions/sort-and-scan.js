/**
 * @param {number[]} nums
 * @return {number}
 */
function missingNumber(nums) {
    nums.sort((a, b) => a - b); // in place: the values now run up from the smallest
    for (let i = 0; i < nums.length; i++) {
        const v = nums[i];
        if (v !== i) { // position i should hold i; it holds more, so i is the hole
            return i;
        }
    }
    return nums.length; // every position held its own number, so n is the one missing
}
