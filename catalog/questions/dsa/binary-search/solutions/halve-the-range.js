/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function search(nums, target) {
    let low = 0, high = nums.length - 1;
    while (low <= high) {
        const mid = low + Math.floor((high - low) / 2);
        const middle = nums[mid];
        if (middle === target) return mid;
        if (middle < target) low = mid + 1;  // everything up to mid is too small
        else high = mid - 1;  // everything from mid on is too big
    }
    return -1;
}
