/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function checkSubarraySum(nums, k) {
    // Remainder -> earliest index where the running total had it; the empty prefix is index -1.
    const firstSeen = new Map([[0, -1]]);
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        total = (total + nums[i]) % k;
        if (!firstSeen.has(total)) {
            firstSeen.set(total, i);
        } else if (i - firstSeen.get(total) >= 2) {
            return true;
        }
    }
    return false;
}
