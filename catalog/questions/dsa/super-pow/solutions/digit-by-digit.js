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
    let result = 1;
    for (const digit of b) {
        result = (powMod(result, 10) * powMod(base, digit)) % MOD;
    }
    return result;
}
