/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countPairs(nums, k) {
    const n = nums.length;
    let total = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const product = nums[i] * nums[j];
            const leftOver = product % k;
            if (leftOver === 0) total++;
        }
    }
    return total;
}
