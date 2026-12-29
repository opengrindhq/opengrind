/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findPermutation(nums) {
    const n = nums.length;
    const full = (1 << n) - 1;
    const INF = 1000000000;
    // step[j][k]: what it costs to go from j to k.
    const step = [];
    for (let j = 0; j < n; j++) step.push(nums.map((value) => Math.abs(j - value)));
    // best[placed][j]: the cheapest way to finish the loop once the set `placed` is used and j was placed last.
    const best = [];
    for (let s = 0; s <= full; s++) best.push(new Array(n).fill(INF));
    for (let j = 0; j < n; j++) best[full][j] = step[j][0];
    // Every set holds 0, the start, so every set is an odd number.
    for (let placed = full - 2; placed > 0; placed -= 2) {
        for (let j = 0; j < n; j++) {
            if (!((placed >> j) & 1)) continue;
            let cheapest = INF;
            for (let k = 0; k < n; k++) {
                if ((placed >> k) & 1) continue;
                const cost = step[j][k] + best[placed | (1 << k)][k];
                cheapest = Math.min(cheapest, cost);
            }
            best[placed][j] = cheapest;
        }
    }
    // Walk from the start. The first k that keeps the cost is the smallest, so equal loops give the first in order.
    const perm = [0];
    let used = 1, cur = 0;
    while (used !== full) {
        for (let k = 0; k < n; k++) {
            if (!((used >> k) & 1) && step[cur][k] + best[used | (1 << k)][k] === best[used][cur]) {
                perm.push(k);
                used |= 1 << k;
                cur = k;
                break;
            }
        }
    }
    return perm;
}
