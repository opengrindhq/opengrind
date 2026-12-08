function primeFactors(n) {
    const factors = [];
    for (let d = 2; d * d <= n; d++) {
        if (n % d === 0) {
            factors.push(d);
            while (n % d === 0) n /= d;
        }
    }
    if (n > 1) factors.push(n);
    return factors;
}
