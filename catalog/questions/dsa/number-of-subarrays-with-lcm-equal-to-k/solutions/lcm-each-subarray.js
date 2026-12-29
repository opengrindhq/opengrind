/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarraysWithLcm(nums, k) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let count = 0;
    for (let start = 0; start < nums.length; start++) {
        for (let end = start; end < nums.length; end++) {
            let value = 1;  // start again from nothing for every subarray
            for (let i = start; i <= end; i++) {
                const x = nums[i];
                value = (value / gcd(value, x)) * x;
                // An LCM never shrinks, so past k it can't be k. Leave before it grows too big to be exact.
                if (value > k) break;
            }
            if (value === k) count++;
        }
    }
    return count;
}
