/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function resultsArray(nums, k) {
    const result = [];
    let run = 0;  // values in a row, ending here, that each step up by exactly one
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (i > 0 && value === nums[i - 1] + 1) {
            run++;
        } else {
            run = 1;
        }
        if (i >= k - 1) {
            result.push(run >= k ? value : -1);
        }
    }
    return result;
}
