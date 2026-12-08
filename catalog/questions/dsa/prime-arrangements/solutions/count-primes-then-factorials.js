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
    let result = 1;
    for (let i = 1; i <= primeCount; i++) result = (result * i) % MOD;
    for (let i = 1; i <= n - primeCount; i++) result = (result * i) % MOD;
    return result;
}
