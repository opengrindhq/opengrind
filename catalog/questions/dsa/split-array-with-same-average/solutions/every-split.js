/**
 * @param {number[]} nums
 * @return {boolean}
 */
function splitArraySameAverage(nums) {
    const n = nums.length;
    const total = nums.reduce((a, b) => a + b, 0);
    // Each mask picks group A. The averages match exactly when part / size === total / n.
    for (let mask = 1; mask < (1 << n) - 1; mask++) {
        let size = 0;
        let part = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                size++;
                part += nums[i];
            }
        }
        // The same test multiplied out, so nothing is rounded.
        const scaled = part * n;
        const needed = total * size;
        if (scaled === needed) return true;
    }
    return false;
}
