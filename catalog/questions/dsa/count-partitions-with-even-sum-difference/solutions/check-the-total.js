/**
 * @param {number[]} nums
 * @return {number}
 */
function countPartitions(nums) {
    let total = 0;
    for (const num of nums) total += num;
    // The difference is the total minus the right sum twice, so it is even exactly when the total is.
    return total % 2 === 0 ? nums.length - 1 : 0;
}
