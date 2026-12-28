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
    const moves = BigInt(k);
    const sign = moves % 2n === 1n ? -1n : 1n;
    const power = modPow(n - 1n, moves, MOD);
    const inverse = modPow(n, MOD - 2n, MOD);
    const mod = (x) => ((x % MOD) + MOD) % MOD;
    const allOther = mod(power - sign);
    const other = allOther * inverse % MOD;
    const allBack = mod(power + (n - 1n) * sign);
    const back = allBack * inverse % MOD;
    const answer = mod(same * back + (copies - same) * other);
    return Number(answer);
}

function modPow(base, exp, mod) {
    let result = 1n;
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
