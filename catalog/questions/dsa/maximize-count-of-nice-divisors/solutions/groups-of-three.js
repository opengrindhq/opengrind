/**
 * @param {number} primeFactors
 * @return {number}
 */
function maxNiceDivisors(primeFactors) {
    const mod = 1000000007n;
    const k = primeFactors;
    if (k <= 3) return k;
    // threes: how many primes get the power 3. last: what the leftover factors multiply the count by.
    let threes, last;
    if (k % 3 === 0) {
        threes = k / 3;
        last = 1n;
    } else if (k % 3 === 1) {
        // One left over: with one of the threes it makes 4, which beats 3 * 1.
        threes = (k - 4) / 3;
        last = 4n;
    } else {
        threes = Math.floor(k / 3);
        last = 2n;
    }
    // Fast power: 3 to the power threes, modulo mod.
    let result = 1n, base = 3n;
    let copies = threes;
    while (copies > 0) {
        if (copies % 2 === 1) result = result * base % mod;
        base = base * base % mod;
        copies = Math.floor(copies / 2);
    }
    const total = result * last % mod;
    return Number(total);
}
