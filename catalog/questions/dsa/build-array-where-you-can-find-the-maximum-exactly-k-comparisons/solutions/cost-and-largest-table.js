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
    ways[0][0] = 1;
    for (let step = 0; step < n; step++) {
        const nxt = Array.from({ length: k + 1 }, () => new Array(m + 1).fill(0));
        for (let c = 0; c <= k; c++) {
            let below = 0;
            for (let v = 1; v <= m; v++) {
                if (c > 0) below = (below + ways[c - 1][v - 1]) % MOD;
                nxt[c][v] = (v * ways[c][v] + below) % MOD;
            }
        }
        ways = nxt;
    }
    let total = 0;
    for (let v = 1; v <= m; v++) total = (total + ways[k][v]) % MOD;
    return total;
}
