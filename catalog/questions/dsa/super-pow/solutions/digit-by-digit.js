/**
 * @param {number} a
 * @param {number[]} b
 * @return {number}
 */
function superPow(a, b) {
    const MOD = 1337;
    const powMod = (x, e) => {
        let r = 1;
        x %= MOD;
        while (e > 0) {
            if (e & 1) r = (r * x) % MOD;
            x = (x * x) % MOD;
            e >>= 1;
        }
        return r;
    };
    const base = a % MOD;
    let result = 1; // a raised to the exponent read so far
    for (const digit of b) {
        // the exponent becomes 10 * exponent + digit: ten old results, and digit new copies of a
        const tens = powMod(result, 10);
        const extra = powMod(base, digit);
        result = (tens * extra) % MOD;
    }
    return result;
}
