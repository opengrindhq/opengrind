/**
 * @param {number} primeFactors
 * @return {number}
 */
function maxNiceDivisors(primeFactors) {
    const mod = 1000000007n;
    let left = BigInt(primeFactors);
    let count = 1n;
    let total = left; // one prime takes every factor
    while (left > 4n) {
        // This prime gets the power 3. What is left moves on to the next prime.
        const power = 3n;
        count = count * power % mod;
        left -= power;
        total = count * left % mod;
    }
    return Number(total);
}
