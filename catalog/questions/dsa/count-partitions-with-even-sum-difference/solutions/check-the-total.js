/**
 * @param {number[]} nums
 * @return {number}
 */
function countPartitions(nums) {
    const total = nums.reduce((a, b) => a + b, 0);
    // The difference is the total minus twice the right sum, so its parity is the total's parity.
    return total % 2 === 0 ? nums.length - 1 : 0;
}
