/**
 * @param {number} n
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function countEdgeDeletions(n, k, m) {
    const mod = BigInt(m);
    const binom = Array.from({length: n + 1}, () => new Array(n + 1).fill(0n));
    for (let i = 0; i <= n; i++) {
        binom[i][0] = 1n % mod;
        for (let j = 1; j <= i; j++) {
            binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % mod;
        }
    }
    const graphs = [];
    for (let s = 0; s <= n; s++) {
        graphs.push(powMod(2n, BigInt(s * (s - 1) / 2), mod));
    }
    const conn = new Array(n + 1).fill(0n);
    for (let s = 1; s <= n; s++) {
        let total = graphs[s];
        for (let t = 1; t < s; t++) {
            const term = binom[s - 1][t - 1] * conn[t] % mod * graphs[s - t] % mod;
            total = (total - term + mod) % mod;
        }
        conn[s] = total;
    }
    const ways = Array.from({length: n + 1}, () => new Array(k + 1).fill(0n));
    ways[0][0] = 1n % mod;
    for (let size = 1; size <= n; size++) {
        for (let comps = 1; comps <= Math.min(k, size); comps++) {
            let total = 0n;
            for (let s = 1; s <= size; s++) {
                const term = binom[size - 1][s - 1] * conn[s] % mod * ways[size - s][comps - 1] % mod;
                total = (total + term) % mod;
            }
            ways[size][comps] = total;
        }
    }
    let answer = ways[n][k];
    if (k === 1) {
        answer = (answer - 1n + mod) % mod;
    }
    return Number(answer);
}

function powMod(base, exp, mod) {
    let result = 1n % mod;
    base %= mod;
    while (exp > 0n) {
        if (exp & 1n) {
            result = result * base % mod;
        }
        base = base * base % mod;
        exp >>= 1n;
    }
    return result;
}
