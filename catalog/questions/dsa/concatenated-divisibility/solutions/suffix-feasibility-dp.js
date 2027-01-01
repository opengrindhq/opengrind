/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function concatenatedDivisibility(nums, k) {
    const n = nums.length;
    const full = (1 << n) - 1;
    const pw = nums.map(x => {
        let p = 1 % k;
        const digits = String(x).length;
        for (let t = 0; t < digits; t++) p = p * 10 % k;
        return p;
    });
    const good = Array.from({length: full + 1}, () => new Array(k).fill(false));
    good[full][0] = true;
    for (let mask = full - 1; mask >= 0; mask--) {
        for (let rem = 0; rem < k; rem++) {
            for (let j = 0; j < n; j++) {
                if (!((mask >> j) & 1) && good[mask | (1 << j)][(rem * pw[j] + nums[j]) % k]) {
                    good[mask][rem] = true;
                    break;
                }
            }
        }
    }
    if (!good[0][0]) return [];
    const order = [...Array(n).keys()].sort((a, b) => nums[a] - nums[b]);
    const out = [];
    let mask = 0, rem = 0;
    while (mask !== full) {
        for (const j of order) {
            if ((mask >> j) & 1) continue;
            const after = mask | (1 << j);
            const nr = (rem * pw[j] + nums[j]) % k;
            if (good[after][nr]) {
                out.push(nums[j]);
                mask = after;
                rem = nr;
                break;
            }
        }
    }
    return out;
}
