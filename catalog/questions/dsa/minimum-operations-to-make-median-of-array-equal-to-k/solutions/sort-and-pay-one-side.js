/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minOperationsToMakeMedianK(nums, k) {
    const s = [...nums].sort((a, b) => a - b);
    const n = s.length, m = Math.floor(n / 2);
    const down = s[m] > k;
    // Going down, places 0 to m must end at k or less. Going up, places m to the end must end at k or more.
    const first = down ? 0 : m, last = down ? m : n - 1;
    let total = 0;
    for (let i = first; i <= last; i++) {
        const value = s[i];
        // A value already on the right side of k stays where it is.
        const cost = down ? Math.max(0, value - k) : Math.max(0, k - value);
        total += cost;
    }
    return total;
}
