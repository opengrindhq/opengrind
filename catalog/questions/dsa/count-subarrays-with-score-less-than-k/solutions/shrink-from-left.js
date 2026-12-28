/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarrays(nums, k) {
    let total = 0, runSum = 0, left = 0;
    for (let right = 0; right < nums.length; right++) {
        runSum += nums[right];
        let length = right - left + 1;
        let score = runSum * length;
        // A longer run from `left` scores even more, so this start is finished: move past it.
        while (score >= k) {
            runSum -= nums[left];
            left++;
            length--;
            score = runSum * length;
        }
        // Every start from `left` to `right` gives a run scoring below k.
        total += length;
    }
    return total;
}
