/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const full = 1 << nums.length;
    const total = new Array(full).fill(0);
    const valid = new Array(full).fill(false);
    for (let mask = 1; mask < full; mask++) {
        const low = mask & -mask; // the first number of the set
        const others = mask ^ low;
        const value = nums[31 - Math.clz32(low)];
        const square = value * value;
        total[mask] = total[others] + square;
        valid[mask] = total[mask] > 0 && (total[mask] & (total[mask] - 1)) === 0;
    }
    const INF = 1000000000; // this set can't be cleared
    const best = new Array(full).fill(INF);
    best[0] = 0;
    for (let mask = 1; mask < full; mask++) {
        const low = mask & -mask; // some group has to take the first number
        const rest = mask ^ low;
        let result = INF;
        let sub = rest;
        while (true) {
            const group = sub | low;
            const left = mask ^ group;
            if (valid[group]) {
                const operations = best[left] + 1;
                result = Math.min(result, operations);
            }
            if (sub === 0) break;
            sub = (sub - 1) & rest;
        }
        best[mask] = result;
    }
    return best[full - 1] < INF ? best[full - 1] : -1;
}
