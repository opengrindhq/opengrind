function isPrime(n) {
    if (n < 2) return false;
    let d = 2;
    while (d * d <= n) {
        const partner = Math.floor(n / d);
        const remainder = n - d * partner;  // the same as n % d
        if (remainder === 0) return false;
        d++;
    }
    return true;
}
