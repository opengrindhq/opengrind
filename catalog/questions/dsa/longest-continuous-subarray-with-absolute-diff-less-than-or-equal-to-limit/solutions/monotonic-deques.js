/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number}
 */
function longestSubarray(nums, limit) {
    const largest = [];
    const smallest = [];
    let largestHead = 0;
    let smallestHead = 0;
    let left = 0;
    let best = 0;
    for (let right = 0; right < nums.length; right++) {
        const value = nums[right];
        while (largest.length > largestHead && nums[largest[largest.length - 1]] <= value) {
            largest.pop();
        }
        largest.push(right);
        while (smallest.length > smallestHead && nums[smallest[smallest.length - 1]] >= value) {
            smallest.pop();
        }
        smallest.push(right);
        while (nums[largest[largestHead]] - nums[smallest[smallestHead]] > limit) {
            left++;
            if (largest[largestHead] < left) {
                largestHead++;
            }
            if (smallest[smallestHead] < left) {
                smallestHead++;
            }
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
