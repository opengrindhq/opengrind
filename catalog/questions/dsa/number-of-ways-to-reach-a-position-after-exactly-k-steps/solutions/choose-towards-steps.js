/**
 * @param {number} startPos
 * @param {number} endPos
 * @param {number} k
 * @return {number}
 */
function numberOfWays(startPos, endPos, k) {
    const MOD = 1000000007n;
    const gap = Math.abs(endPos - startPos);
    if (gap > k || (k - gap) % 2 !== 0) return 0;
    // Steps towards the end: their count minus the steps away from the end equals the gap.
    const towards = (k + gap) / 2;
    let num = 1n;
    let den = 1n;
    for (let i = 0; i < towards; i++) {
        const slots = k - i; // steps still free for this one
        num = (num * BigInt(slots)) % MOD;
        den = (den * BigInt(i + 1)) % MOD;
    }
    return Number((num * modPow(den, MOD - 2n, MOD)) % MOD);
}

function modPow(base, exp, mod) {
    let result = 1n;
    base %= mod;
    while (exp > 0n) {
        if (exp & 1n) result = (result * base) % mod;
        base = (base * base) % mod;
        exp >>= 1n;
    }
    return result;
}
