/**
 * @param {number} m
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function distanceSum(m, n, k) {
    const MOD = 1000000007n;
    const cells = m * n;
    // Distances summed over ordered pairs of cells, halved for unordered pairs.
    const ordered = n * n * (m * (m * m - 1) / 3) + m * m * (n * (n * n - 1) / 3);
    const pairTotal = BigInt(ordered / 2);

    // Each pair of cells appears together in C(cells - 2, k - 2) placements.
    let num = 1n, den = 1n;
    for (let i = 0; i < k - 2; i++) {
        num = (num * BigInt(cells - 2 - i)) % MOD;
        den = (den * BigInt(i + 1)) % MOD;
    }
    let inv = 1n, base = den, e = MOD - 2n;
    while (e > 0n) {
        if (e & 1n) inv = (inv * base) % MOD;
        base = (base * base) % MOD;
        e >>= 1n;
    }
    const ways = (num * inv) % MOD;
    return Number(((pairTotal % MOD) * ways) % MOD);
}
