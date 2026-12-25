function isPrime(n) {
    if (n < 2) return false;
    for (let d = 2; d < n; d++) {
        const remainder = n % d;
        if (remainder === 0) return false;
    }
    return true;
}
