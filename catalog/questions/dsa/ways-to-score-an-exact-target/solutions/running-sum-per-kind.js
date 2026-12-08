/**
 * @param {number} target
 * @param {number[][]} types
 * @return {number}
 */
function waysToReachTarget(target, types) {
    const MOD = 1000000007;
    let ways = new Array(target + 1).fill(0);  // ways[t]: ways to score exactly t using the kinds so far
    ways[0] = 1;
    for (const [count, marks] of types) {
        const next = new Array(target + 1).fill(0);
        for (let t = 0; t <= target; t++) {
            let v = ways[t];
            if (t >= marks) v += next[t - marks];
            // Drop the old ways that would need more than `count` questions of this kind.
            if (t >= (count + 1) * marks) v -= ways[t - (count + 1) * marks];
            next[t] = ((v % MOD) + MOD) % MOD;
        }
        ways = next;
    }
    return ways[target];
}
