/**
 * @param {number} n
 * @param {number[][]} requirements
 * @return {number}
 */
function numberOfPermutations(n, requirements) {
    const MOD = 1000000007;
    let cap = 0;
    for (const [, cnt] of requirements) cap = Math.max(cap, cnt);
    // required[e] is the inversion count the prefix ending at e must have, or -1 when no requirement ends there.
    const required = new Array(n).fill(-1);
    for (const [end, cnt] of requirements) required[end] = cnt;
    // ways[t]: how many ways the first few values can be placed so the prefix has t inversions.
    const start = new Array(cap + 1).fill(0);
    start[0] = 1;
    let ways = start;
    for (let i = 0; i < n; i++) {
        // prefix[x] adds up the first x counts.
        // The value at position i adds between 0 and i inversions.
        const prefix = new Array(cap + 2).fill(0);
        for (let t = 0; t <= cap; t++) prefix[t + 1] = (prefix[t] + ways[t]) % MOD;
        const fresh = new Array(cap + 1).fill(0);
        for (let t = 0; t <= cap; t++) {
            const low = Math.max(0, t - i);
            const whole = prefix[t + 1];
            const cut = prefix[low];
            fresh[t] = ((whole - cut) % MOD + MOD) % MOD;
        }
        if (required[i] >= 0) {
            for (let t = 0; t <= cap; t++) {
                if (t !== required[i]) fresh[t] = 0;
            }
        }
        ways = fresh;
    }
    return ways.reduce((sum, w) => (sum + w) % MOD, 0);
}
