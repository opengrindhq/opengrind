/**
 * @param {number} n
 * @return {number}
 */
function stringCount(n) {
    const MOD = 1000000007n;
    const power = (base, e) => {
        let result = 1n;
        let b = BigInt(base) % MOD;
        let x = BigInt(e);
        while (x > 0n) {
            if (x & 1n) result = result * b % MOD;
            b = b * b % MOD;
            x >>= 1n;
        }
        return result;
    };
    const atMostOneE = (alphabet) => {
        const others = alphabet - 1;
        return (power(others, n) + BigInt(n) * power(others, n - 1)) % MOD;
    };
    const total = power(26, n);
    const singles = (2n * power(25, n) + atMostOneE(26)) % MOD;
    const pairs = (atMostOneE(25) + power(24, n) + atMostOneE(25)) % MOD;
    const triple = atMostOneE(24);
    const bad = ((singles - pairs + triple) % MOD + MOD) % MOD;
    return Number((total - bad + MOD) % MOD);
}
