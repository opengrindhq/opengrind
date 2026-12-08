/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findPermutation(nums) {
    const n = nums.length;
    const full = (1 << n) - 1;
    const INF = 1000000000;
    // best[placed][j]: the cheapest cost to finish the loop when the set `placed` is used and j was placed last.
    const best = [];
    for (let s = 0; s <= full; s++) best.push(new Array(n).fill(INF));
    for (let j = 0; j < n; j++) best[full][j] = Math.abs(j - nums[0]);
    for (let placed = full - 1; placed > 0; placed--) {
        if (!(placed & 1)) continue;
        for (let j = 0; j < n; j++) {
            if (!((placed >> j) & 1)) continue;
            for (let k = 0; k < n; k++) {
                if ((placed >> k) & 1) continue;
                const cost = Math.abs(j - nums[k]) + best[placed | (1 << k)][k];
                best[placed][j] = Math.min(best[placed][j], cost);
            }
        }
    }
    const perm = [0];
    let used = 1, cur = 0;
    while (used !== full) {
        for (let k = 0; k < n; k++) {
            if (!((used >> k) & 1) && Math.abs(cur - nums[k]) + best[used | (1 << k)][k] === best[used][cur]) {
                perm.push(k);
                used |= 1 << k;
                cur = k;
                break;
            }
        }
    }
    return perm;
}
