/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isIdealPermutation(nums) {
    const n = nums.length;
    let globalCount = 0;
    let localCount = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            if (nums[i] > nums[j]) {
                globalCount++;
                // A pair of neighbours belongs to both counts.
                if (j === i + 1) {
                    localCount++;
                }
            }
        }
    }
    return globalCount === localCount;
}
