/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function checkSubarraySum(nums, k) {
    // Remainder -> first index where the running total left it; -1 is before the list.
    const firstSeen = new Map([[0, -1]]);
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        total += nums[i];
        const remainder = total % k;
        if (!firstSeen.has(remainder)) {
            firstSeen.set(remainder, i);
        }
        const first = firstSeen.get(remainder);
        const length = i - first;  // how many numbers were added since then; 0 when the remainder is new
        if (length >= 2) return true;
    }
    return false;
}
