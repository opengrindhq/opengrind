function nthPrime(n) {
    const limit = 110000;
    const composite = new Array(limit + 1).fill(false);
    const primes = [];
    for (let i = 2; i <= limit; i++) {
        if (!composite[i]) {
            primes.push(i);
            for (let j = i * i; j <= limit; j += i) composite[j] = true;
        }
    }
    return primes[n - 1];
}
