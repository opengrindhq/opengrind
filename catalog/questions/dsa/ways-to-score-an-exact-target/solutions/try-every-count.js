/**
 * @param {number} target
 * @param {number[][]} types
 * @return {number}
 */
function waysToReachTarget(target, types) {
    const MOD = 1000000007;
    const start = new Array(target + 1).fill(0);  // before any kind: one way to score 0, by solving nothing
    start[0] = 1;
    let ways = start;
    for (const [count, marks] of types) {
        const before = ways;  // before[t]: ways to score exactly t with the kinds already handled
        ways = new Array(target + 1).fill(0);  // ways[t]: the same, with this kind as well
        for (let t = 0; t <= target; t++) {
            const fit = Math.floor(t / marks);  // how many questions of this kind fit in t points
            const most = Math.min(count, fit);
            const skip = before[t];  // solve none of this kind
            let some = 0;  // solve 1, 2, ... or `most` of this kind
            for (let used = 1; used <= most; used++) {
                const left = t - used * marks;
                some += before[left];
            }
            ways[t] = (skip + some) % MOD;
        }
    }
    return ways[target];
}
