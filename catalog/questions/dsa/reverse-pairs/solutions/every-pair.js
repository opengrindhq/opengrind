/**
 * @param {number[]} nums
 * @return {number}
 */
function reversePairs(nums) {
    let count = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const twice = 2 * nums[j];
            if (nums[i] > twice) count++;
        }
    }
    return count;
}
