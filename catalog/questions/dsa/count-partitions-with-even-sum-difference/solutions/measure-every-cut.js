/**
 * @param {number[]} nums
 * @return {number}
 */
function countPartitions(nums) {
    let total = 0;
    for (const num of nums) total += num;
    let left = 0;
    let count = 0;
    // The last position is not a cut: nothing would be left on the right.
    for (let i = 0; i < nums.length - 1; i++) {
        const moved = nums[i]; // the one number that crosses to the left part
        left += moved;
        const right = total - left;
        const difference = left - right;
        if (difference % 2 === 0) count++;
    }
    return count;
}
