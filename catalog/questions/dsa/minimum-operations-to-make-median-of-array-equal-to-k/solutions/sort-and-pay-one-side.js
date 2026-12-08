/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minOperationsToMakeMedianK(nums, k) {
    const s = [...nums].sort((a, b) => a - b);
    const n = s.length, m = Math.floor(n / 2);
    // The median is s[m]. Only the side of it that is on the wrong side of k has to move.
    let total = 0;
    if (s[m] > k) {
        for (let i = 0; i <= m; i++) total += Math.max(0, s[i] - k);
    } else if (s[m] < k) {
        for (let i = m; i < n; i++) total += Math.max(0, k - s[i]);
    }
    return total;
}
