/**
 * @param {number[]} nums
 * @param {number} indexDifference
 * @param {number} valueDifference
 * @return {number[]}
 */
function findIndices(nums, indexDifference, valueDifference) {
    let low = -1, high = -1;
    for (let j = indexDifference; j < nums.length; j++) {
        const i = j - indexDifference;
        if (low === -1 || nums[i] < nums[low]) low = i;
        if (high === -1 || nums[i] > nums[high]) high = i;
        if (nums[j] - nums[low] >= valueDifference) return [low, j];
        if (nums[high] - nums[j] >= valueDifference) return [high, j];
    }
    return [-1, -1];
}
