/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximumSubarraySum(nums, k) {
    let best = 0, found = false;
    for (let i = 0; i < nums.length; i++) {
        let total = 0;
        for (let j = i; j < nums.length; j++) {
            total += nums[j];  // the sum of the run from i to j
            const gap = Math.abs(nums[i] - nums[j]);
            if (gap === k && (!found || total > best)) {
                best = total;
                found = true;
            }
        }
    }
    return found ? best : 0;
}
