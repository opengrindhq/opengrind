/**
 * @param {number[][]} queries
 * @return {number[]}
 */
function findProductsOfElements(queries) {
    // BigInt keeps the exponent sums exact: they run past 2^53 at the largest positions.
    // Sum of the exponents of the first `count` entries of the big sequence.
    const exponentSum = (count) => {
        let used = 0n; // entries held by the numbers 0 .. x-1
        let exps = 0n; // exponent sum of those entries
        let ones = 0n; // how many bits of x are set
        let posSum = 0n; // sum of the positions of those bits
        let x = 0n; // every number below x is passed
        // Jump over the biggest block of numbers that still fits in count, then the next size down.
        for (let b = 50n; b >= 0n; b--) {
            const size = 1n << b;
            // The block is x .. x + size - 1. All its numbers have x's bits, and each of the b lower
            // bits is set in half of them.
            const blockLen = ones * size + (b * size) / 2n;
            if (used + blockLen <= count) {
                const half = size / 2n;
                const lowExps = (b * (b - 1n)) / 2n; // the exponents 0 to b - 1, added up
                const added = posSum * size + lowExps * half;
                exps += added;
                used += blockLen;
                ones += 1n;
                posSum += b;
                x += size;
            }
        }
        // What is left comes from the power list of x itself, smallest power first.
        let remaining = count - used;
        for (let bit = 0n; bit <= 50n && remaining > 0n; bit++) {
            if (((x >> bit) & 1n) === 1n) {
                exps += bit;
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

    return queries.map(([start, end, mod]) => {
        // Every entry is a power of two, so the product is 2 raised to the sum of the exponents.
        const upToEnd = exponentSum(BigInt(end) + 1n);
        const beforeStart = exponentSum(BigInt(start));
        const e = upToEnd - beforeStart;
        return Number(powMod(2n, e, BigInt(mod)));
    });
}
