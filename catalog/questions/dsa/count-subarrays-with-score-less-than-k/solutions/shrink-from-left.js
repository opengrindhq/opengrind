/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarrays(nums, k) {
    let total = 0, runSum = 0, left = 0;
    for (let right = 0; right < nums.length; right++) {
        runSum += nums[right];
        while (runSum * (right - left + 1) >= k) {
            runSum -= nums[left];
            left++;
        }
        total += right - left + 1;
    }
    return total;
}
