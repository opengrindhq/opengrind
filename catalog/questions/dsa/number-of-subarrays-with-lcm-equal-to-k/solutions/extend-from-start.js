/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarraysWithLcm(nums, k) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let count = 0;
    for (let start = 0; start < nums.length; start++) {
        let value = 1;
        for (let end = start; end < nums.length; end++) {
            value = (value / gcd(value, nums[end])) * nums[end];  // the LCM of nums[start..end]
            const remainder = k % value;
            // Every longer subarray from this start has an LCM that is a multiple of value.
            if (remainder !== 0) break;
            if (value === k) count++;
        }
    }
    return count;
}
