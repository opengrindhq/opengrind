/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function countPairsWithSum(nums, target) {
    let count = 0;
    const n = nums.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const pairSum = nums[i] + nums[j];
            if (pairSum === target) {
                count += 1;
            }
        }
    }
    return count;
}
