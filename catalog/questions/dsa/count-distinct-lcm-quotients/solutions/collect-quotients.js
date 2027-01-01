function countDistinctLcmQuotients(a) {
    if (a === 0) return 1;
    const gcd = (m, n) => {
        while (n > 0) [m, n] = [n, m % n];
        return m;
    };
    const seen = new Set();
    // gcd(x + a, a) equals gcd(x, a), so past a nothing new can appear.
    for (let x = 1; x <= a; x++) {
        const shared = gcd(x, a);
        const quotient = a / shared;  // the same as lcm(x, a) / x
        seen.add(quotient);
    }
    return seen.size;
}
