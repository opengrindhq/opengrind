/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function resultsArray(nums, k) {
    const result = [];
    for (let start = 0; start + k <= nums.length; start++) {
        const end = start + k - 1;
        let score = nums[end];
        for (let i = start + 1; i <= end; i++) {
            const step = nums[i] - nums[i - 1];
            if (step !== 1) {
                score = -1;
                break;
            }
        }
        result.push(score);
    }
    return result;
}
