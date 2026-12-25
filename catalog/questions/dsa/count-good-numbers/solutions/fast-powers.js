/**
 * @param {number} n
 * @return {number}
 */
function countGoodNumbers(n) {
    // Two remainders multiplied can pass the largest exact integer of a number, so the powers use BigInt.
    const mod = 1000000007n;
    // Even positions are 0, 2, 4, ...; there are (n + 1) / 2 of them. The rest are odd.
    const evenPositions = Math.floor((n + 1) / 2);
    const oddPositions = Math.floor(n / 2);
    const evenWays = power(5n, evenPositions, mod);
    const oddWays = power(4n, oddPositions, mod);
    const total = (evenWays * oddWays) % mod;
    return Number(total);
}

function power(base, exp, mod) {
    let result = 1n;
    let left = exp;
    while (left > 0) {
        if (left % 2 === 1) {
            result = (result * base) % mod;
        }
        base = (base * base) % mod;
        left = Math.floor(left / 2);
    }
    return result;
}
