/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countPairs(nums, k) {
    let count = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const product = i * j;
            const remainder = product % k;
            const passes = nums[i] === nums[j] && remainder === 0;
            if (passes) count++;
        }
    }
    return count;
}
