function nthMagicalNumber(n, a, b) {
    const MOD = 1000000007;
    const gcd = (x, y) => {
        while (y !== 0) {
            [x, y] = [y, x % y];
        }
        return x;
    };
    const both = (a / gcd(a, b)) * b;
    // The bound is n times the smaller divisor, at most 4 * 10^13, which is exact in a double.
    let lo = 1, hi = n * Math.min(a, b);
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const count = Math.floor(mid / a) + Math.floor(mid / b) - Math.floor(mid / both);
        if (count >= n) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo % MOD;
}
