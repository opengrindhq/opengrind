/**
 * @param {number} n
 * @param {number} maxValue
 * @return {number}
 */
function idealArrays(n, maxValue) {
    const MOD = 1000000007;
    const MODn = BigInt(MOD);
    // A chain of levels + 1 values needs 2^levels <= maxValue.
    let levels = 0;
    while (2 ** (levels + 1) <= maxValue) levels++;
    // row[k] = C(n - 1, k), built with Pascal's rule.
    const row = new Array(levels + 1).fill(0);
    row[0] = 1;
    for (let i = 0; i < n - 1; i++) {
        for (let k = levels; k >= 1; k--) row[k] = (row[k] + row[k - 1]) % MOD;
    }
    // chains[v]: rising divisor chains of the current length that end at v.
    let chains = new Array(maxValue + 1).fill(1);
    chains[0] = 0;
    let total = 0n;
    for (let k = 0; k <= levels && k <= n - 1; k++) {
        let sum = 0;
        for (let v = 1; v <= maxValue; v++) sum += chains[v];
        total = (total + BigInt(row[k]) * BigInt(sum % MOD)) % MODn;
        const next = new Array(maxValue + 1).fill(0);
        for (let d = 1; d <= maxValue; d++) {
            if (chains[d] === 0) continue;
            for (let m = 2 * d; m <= maxValue; m += d) next[m] = (next[m] + chains[d]) % MOD;
        }
        chains = next;
    }
    return Number(total);
}
