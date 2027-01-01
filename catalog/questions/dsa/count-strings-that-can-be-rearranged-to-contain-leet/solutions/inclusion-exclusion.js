/**
 * @param {number} n
 * @return {number}
 */
function stringCount(n) {
    const MOD = 1000000007n;
    const power = (base, exponent) => {
        let result = 1n;
        base %= MOD;
        while (exponent > 0n) {
            if (exponent & 1n) result = result * base % MOD;
            base = base * base % MOD;
            exponent >>= 1n;
        }
        return result;
    };
    const length = BigInt(n);
    // Strings over `alphabet` letters, one of which is e, with at most one e.
    const atMostOneE = (alphabet) => {
        const others = alphabet - 1n;
        const noE = power(others, length);
        const rest = power(others, length - 1n); // the places around a single e
        const oneE = length * rest % MOD;
        return (noE + oneE) % MOD;
    };
    const total = power(26n, length);
    const fewE = atMostOneE(26n);
    const noLFewE = atMostOneE(25n); // the same count as no t, few e
    const allThree = atMostOneE(24n);
    const noL = power(25n, length); // the same count as no t
    const noLNoT = power(24n, length);
    // Take away the strings that break a rule, add the overlaps back, take away the triple.
    const singles = 2n * noL + fewE;
    const pairs = noLNoT + 2n * noLFewE;
    const triple = allThree;
    const bad = ((singles - pairs + triple) % MOD + MOD) % MOD;
    const good = (total - bad + MOD) % MOD;
    return Number(good);
}
