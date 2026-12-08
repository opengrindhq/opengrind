/**
 * @param {number} n
 * @return {number}
 */
function countGoodNumbers(n) {
    // n can reach 10^15, and products of two residues can pass the exact range of a number, so use BigInt.
    const mod = 1000000007n;
    const power = (base, exp) => {
        let result = 1n;
        base %= mod;
        while (exp > 0n) {
            if (exp & 1n) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1n;
        }
        return result;
    };
    const big = BigInt(n);
    // Even positions are 0, 2, 4, ...; there are (n + 1) / 2 of them.
    return Number(power(5n, (big + 1n) / 2n) * power(4n, big / 2n) % mod);
}
