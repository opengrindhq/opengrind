/**
 * @param {number} n
 * @param {number} maxValue
 * @return {number}
 */
function idealArrays(n, maxValue) {
    const MOD = 1000000007;
    // ways[v]: ideal arrays of the current length that end at v.
    let ways = new Array(maxValue + 1).fill(1);
    ways[0] = 0;
    for (let length = 2; length <= n; length++) {
        const nxt = new Array(maxValue + 1).fill(0);
        for (let d = 1; d <= maxValue; d++) {
            // Any multiple of d may come next, d itself included.
            for (let m = d; m <= maxValue; m += d) nxt[m] = (nxt[m] + ways[d]) % MOD;
        }
        ways = nxt;
    }
    let total = 0;
    for (let v = 1; v <= maxValue; v++) total = (total + ways[v]) % MOD;
    return total;
}
