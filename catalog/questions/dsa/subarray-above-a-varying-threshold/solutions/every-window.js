/**
 * @param {number[]} nums
 * @param {number} threshold
 * @return {number}
 */
function validSubarraySize(nums, threshold) {
    let best = -1;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        let smallest = nums[i];
        for (let j = i; j < n; j++) {
            smallest = Math.min(smallest, nums[j]);
            const size = j - i + 1;
            const product = smallest * size;
            if (product > threshold) best = Math.max(best, size);
        }
    }
    return best;
}
