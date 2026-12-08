/**
 * @param {number[][]} queries
 * @return {number[]}
 */
function findProductsOfElements(queries) {
    // BigInt keeps the exponent sums exact: they run past 2^53 at the largest positions.
    // Sum of the exponents of the first `count` entries of the big sequence.
    const exponentSum = (count) => {
        let x = 0n, used = 0n, exps = 0n, ones = 0n, posSum = 0n;
        for (let b = 50n; b >= 0n; b--) {
            const half = (1n << b) >> 1n;
            const blockLen = (ones << b) + b * half;
            if (used + blockLen <= count) {
                exps += (posSum << b) + half * ((b * (b - 1n)) / 2n);
                used += blockLen;
                x |= 1n << b;
                ones += 1n;
                posSum += b;
            }
        }
        let remaining = count - used;
        for (let b = 0n; b <= 50n && remaining > 0n; b++) {
            if (((x >> b) & 1n) === 1n) {
                exps += b;
                remaining -= 1n;
            }
        }
        return exps;
    };

    const powMod = (base, e, mod) => {
        let result = 1n % mod, b = base % mod;
        while (e > 0n) {
            if (e & 1n) result = (result * b) % mod;
            b = (b * b) % mod;
            e >>= 1n;
        }
        return result;
    };

    return queries.map(([from, to, mod]) => {
        const e = exponentSum(BigInt(to) + 1n) - exponentSum(BigInt(from));
        return Number(powMod(2n, e, BigInt(mod)));
    });
}
