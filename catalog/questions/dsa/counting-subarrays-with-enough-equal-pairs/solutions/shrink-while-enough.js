/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countGood(nums, k) {
    const counts = new Map();
    let pairs = 0;
    let total = 0;
    let left = 0;
    for (let right = 0; right < nums.length; right++) {
        const value = nums[right];
        pairs += counts.get(value) || 0;
        counts.set(value, (counts.get(value) || 0) + 1);
        while (pairs - ((counts.get(nums[left]) || 0) - 1) >= k) {
            const outgoing = nums[left];
            pairs -= counts.get(outgoing) - 1;
            counts.set(outgoing, counts.get(outgoing) - 1);
            left++;
        }
        if (pairs >= k) total += left + 1;
    }
    return total;
}
