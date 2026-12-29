/**
 * @param {number[]} nums
 * @return {number}
 */
function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}

function minOperations(nums) {
    const n = nums.length;
    let ones = 0;
    for (const x of nums) {
        if (x === 1) ones++;
    }
    if (ones > 0) return n - ones;

    let best = n + 1; // longer than any run, so it means none found yet
    for (let start = 0; start < n; start++) {
        let g = 0;
        for (let end = start; end < n; end++) {
            g = gcd(g, nums[end]);
            if (g === 1) {
                const length = end - start + 1;
                best = Math.min(best, length);
                break;
            }
        }
    }
    if (best > n) return -1;
    const make = best - 1; // moves to make the first 1
    const spread = n - 1; // one move for every other value
    return make + spread;
}
