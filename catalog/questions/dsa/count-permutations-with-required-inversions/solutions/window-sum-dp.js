/**
 * @param {number} n
 * @param {number[][]} requirements
 * @return {number}
 */
function numberOfPermutations(n, requirements) {
    const MOD = 1000000007;
    let cap = 0;
    for (const [, cnt] of requirements) cap = Math.max(cap, cnt);
    // required[e] is the inversion count the values up to position e must have, or -1 when no requirement ends there.
    const required = new Array(n).fill(-1);
    for (const [end, cnt] of requirements) required[end] = cnt;
    // One value alone has no inversions.
    if (required[0] > 0) return 0;
    const first = new Array(cap + 1).fill(0);
    first[0] = 1;
    // ways[t]: how many orders of the values so far have t inversions.
    let ways = first;
    for (let i = 1; i < n; i++) {
        const before = ways;
        ways = new Array(cap + 1).fill(0);
        for (let t = 0; t <= cap; t++) {
            // The value at position i adds between 0 and i inversions, so the values before it had from `low` to t.
            const low = Math.max(0, t - i);
            let found = 0;
            for (let earlier = low; earlier <= t; earlier++) found += before[earlier];
            // Where a requirement ends, only its own count is kept.
            if (required[i] < 0 || t === required[i]) ways[t] = found % MOD;
        }
    }
    return ways.reduce((sum, w) => (sum + w) % MOD, 0);
}
