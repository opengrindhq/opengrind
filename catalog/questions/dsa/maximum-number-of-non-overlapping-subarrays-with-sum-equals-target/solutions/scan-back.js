/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function maxNonOverlapping(nums, target) {
    let free = 0;
    let count = 0;
    for (let end = 0; end < nums.length; end++) {
        let total = 0;
        for (let start = end; start >= free; start--) {
            total += nums[start];
            if (total === target) {
                count++;
                free = end + 1;
                break;
            }
        }
    }
    return count;
}
