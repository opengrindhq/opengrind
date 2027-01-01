function countGoodArrays(n, m, k) {
    const MOD = 1000000007n;
    const modPow = (base, exp) => {
        let result = 1n;
        let b = BigInt(base) % MOD;
        let e = BigInt(exp);
        while (e > 0n) {
            if (e & 1n) result = result * b % MOD;
            b = b * b % MOD;
            e >>= 1n;
        }
        return result;
    };
    const spots = n - 1, changes = spots - k;
    // shapes = spots! / (k! * changes!), with the division done by a modular inverse.
    let orders = 1n, repeats = 1n;
    for (let placed = 2; placed <= spots; placed++) orders = orders * BigInt(placed) % MOD;
    for (let copy = 2; copy <= k; copy++) repeats = repeats * BigInt(copy) % MOD;
    for (let change = 2; change <= changes; change++) repeats = repeats * BigInt(change) % MOD;
    const undo = modPow(repeats, MOD - 2n);
    const shapes = orders * undo % MOD;
    const fills = BigInt(m) * modPow(m - 1, changes) % MOD;
    const answer = shapes * fills % MOD;
    return Number(answer);
}
