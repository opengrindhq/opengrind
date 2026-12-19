/**
 * @param {number[]} nums
 * @return {number}
 */
function missingNumber(nums) {
    const seen = new Set(nums); // every value the list holds
    for (let v = 0; v <= nums.length; v++) { // every value from 0 to n
        if (!seen.has(v)) {
            return v;
        }
    }
    return -1; // not reached: one value from 0 to n is always missing
}
