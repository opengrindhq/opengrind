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
        for (let j = start; j < nums.length; j++) {
            value = (value / gcd(value, nums[j])) * nums[j];
            // Longer subarrays from this start have a least common multiple that is a multiple of value.
            if (k % value !== 0) break;
            if (value === k) count++;
        }
    }
    return count;
}
