function totient(n) {
    let result = n; // the numbers still standing
    let m = n; // what is left of n to split into primes
    for (let p = 2; p * p <= m; p++) {
        if (m % p === 0) {
            while (m % p === 0) m /= p;
            const removed = result / p;
            result -= removed;
        }
    }
    if (m > 1) {
        const removed = result / m;
        result -= removed;
    }
    return result;
}
