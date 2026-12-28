function primesUpTo(n) {
    const primes = [];
    for (let k = 2; k <= n; k++) {
        let d = 2;
        while (d < k && k % d !== 0) d++;
        const isPrime = d === k;
        if (isPrime) primes.push(k);
    }
    return primes;
}
