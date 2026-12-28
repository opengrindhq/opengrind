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
            const skip = before[t];  // solve none of this kind
            const back = t - marks;
            const ready = back >= 0 ? ways[back] : 0;  // solve one more on top of every way to score `back`
            // Drop the old ways that would need more than `count` questions of this kind.
            const far = t - (count + 1) * marks;
            const over = far >= 0 ? before[far] : 0;
            ways[t] = (skip + ready - over + MOD) % MOD;  // + MOD: the difference can be below zero
        }
    }
    return ways[target];
}
