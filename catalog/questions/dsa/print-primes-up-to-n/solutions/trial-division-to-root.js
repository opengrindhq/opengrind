function primesUpTo(n) {
    const primes = [];
    for (let k = 2; k <= n; k++) {
        let d = 2;
        while (d * d <= k && k % d !== 0) d++;
        const isPrime = d * d > k;
        if (isPrime) primes.push(k);
    }
    return primes;
}
