/**
 * @param {number} n
 * @param {number} m
 * @param {number} k
 * @return {number}
 */
function numOfArrays(n, m, k) {
    const MOD = 1000000007;
    // ways[c][v]: arrays built so far with c raises whose largest value is v.
    let ways = Array.from({ length: k + 1 }, () => new Array(m + 1).fill(0));
    ways[0][0] = 1; // the empty array: the running best is 0
    for (let length = 1; length <= n; length++) {
        const before = ways;
        ways = Array.from({ length: k + 1 }, () => new Array(m + 1).fill(0));
        for (let c = 0; c <= k; c++) {
            const keep = new Array(m + 1).fill(0); // the new value is at most v, and v was already the best
            const rise = new Array(m + 1).fill(0); // the new value is v, and it beats a smaller best
            for (let v = 1; v <= m; v++) {
                keep[v] = (v * before[c][v]) % MOD;
                if (c > 0) rise[v] = (rise[v - 1] + before[c - 1][v - 1]) % MOD;
                ways[c][v] = (keep[v] + rise[v]) % MOD;
            }
        }
    }
    let total = 0;
    for (let v = 1; v <= m; v++) total = (total + ways[k][v]) % MOD;
    return total;
}
