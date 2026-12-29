/**
 * @param {number} primeFactors
 * @return {number}
 */
function maxNiceDivisors(primeFactors) {
    const mod = 1000000007n;
    // best[b] is the true count for b prime factors, with no remainder taken, so counts can be compared.
    // With none left to share there is one way to go on: stop.
    const best = [1n];
    for (let budget = 1; budget <= primeFactors; budget++) {
        // The first prime takes `power` of the factors, and the other primes share the rest.
        const counts = [];
        for (let power = 1; power <= budget; power++) counts.push(BigInt(power) * best[budget - power]);
        const most = counts.reduce((a, b) => (a > b ? a : b));
        best.push(most);
    }
    return Number(best[primeFactors] % mod);
}
