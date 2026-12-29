/**
 * @param {number} n
 * @return {number}
 */
function numPrimeArrangements(n) {
    const MOD = 1000000007;
    let primeCount = 0;
    for (let x = 2; x <= n; x++) {
        let prime = true;
        for (let d = 2; d * d <= x; d++) {
            if (x % d === 0) {
                prime = false;
                break;
            }
        }
        if (prime) primeCount++;
    }
    const otherCount = n - primeCount;
    let result = 1;
    for (let primesLeft = 1; primesLeft <= primeCount; primesLeft++) {
        result = (result * primesLeft) % MOD;
    }
    for (let othersLeft = 1; othersLeft <= otherCount; othersLeft++) {
        result = (result * othersLeft) % MOD;
    }
    return result;
}
