/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const n = nums.length;
    const full = (1 << n) - 1;
    const total = new Array(full + 1).fill(0);
    for (let mask = 1; mask <= full; mask++) {
        const low = mask & -mask;
        const v = nums[31 - Math.clz32(low)];
        total[mask] = total[mask ^ low] + v * v;
    }
    const valid = new Array(full + 1).fill(false);
    for (let mask = 1; mask <= full; mask++) {
        const s = total[mask];
        valid[mask] = s > 0 && (s & (s - 1)) === 0;
    }
    const INF = 1000000000;
    const best = new Array(full + 1).fill(INF);
    best[0] = 0;
    for (let mask = 1; mask <= full; mask++) {
        const low = mask & -mask;
        const rest = mask ^ low;
        let sub = rest;
        while (true) {
            const group = sub | low;
            if (valid[group] && best[mask ^ group] + 1 < best[mask]) {
                best[mask] = best[mask ^ group] + 1;
            }
            if (sub === 0) break;
            sub = (sub - 1) & rest;
        }
    }
    return best[full] < INF ? best[full] : -1;
}
