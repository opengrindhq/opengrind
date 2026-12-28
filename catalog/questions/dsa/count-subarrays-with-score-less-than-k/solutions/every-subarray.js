/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarrays(nums, k) {
    let total = 0;
    for (let start = 0; start < nums.length; start++) {
        let runSum = 0;
        for (let end = start; end < nums.length; end++) {
            runSum += nums[end];
            const length = end - start + 1;
            const score = runSum * length;
            if (score < k) total++;
        }
    }
    return total;
}
