/**
 * @param {string} s
 * @param {string} t
 * @param {number} k
 * @return {number}
 */
function numberOfWays(s, t, k) {
    const MOD = 1000000007n;
    const n = BigInt(s.length);
    const doubled = s + s;
    if (!doubled.includes(t)) {
        return 0;
    }
    const period = BigInt(doubled.indexOf(s, 1));
    const copies = n / period;
    const same = s === t ? 1n : 0n;
    // After each move: ways to stand on the start, and ways to stand on one fixed other rotation.
    let start = 1n, other = 0n;
    for (let i = 0; i < k; i++) {
        [start, other] = [(n - 1n) * other % MOD, (start + (n - 2n) * other) % MOD];
    }
    return Number((same * start + (copies - same) * other) % MOD);
}
