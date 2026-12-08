/**
 * @param {number[]} nums
 * @return {boolean}
 */
function splitArraySameAverage(nums) {
    const n = nums.length;
    const half = Math.floor(n / 2);
    const total = nums.reduce((a, b) => a + b, 0);
    // reach[k][s] is 1 when some k of the numbers add up to s.
    const reach = [];
    for (let k = 0; k <= half; k++) reach.push(new Uint8Array(total + 1));
    reach[0][0] = 1;
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        for (let k = Math.min(i + 1, half); k >= 1; k--) {
            const from = reach[k - 1];
            const to = reach[k];
            for (let s = total; s >= x; s--) {
                if (from[s - x]) to[s] = 1;
            }
        }
    }
    // The group of k numbers must total k * total / n exactly.
    for (let k = 1; k <= half; k++) {
        if ((total * k) % n !== 0) continue;
        if (reach[k][(total * k) / n]) return true;
    }
    return false;
}
