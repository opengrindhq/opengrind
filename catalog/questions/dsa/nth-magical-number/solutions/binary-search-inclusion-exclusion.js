function nthMagicalNumber(n, a, b) {
    const MOD = 1000000007;
    const gcd = (x, y) => {
        while (y !== 0) {
            [x, y] = [y, x % y];
        }
        return x;
    };
    const both = (a / gcd(a, b)) * b;  // the smallest number both divide
    // The first n multiples of the smaller number are all magical, so the answer is never above the nth.
    // That is at most 4 * 10^13, which is exact in a double.
    let lo = 1, hi = n * Math.min(a, b);
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const in_a = Math.floor(mid / a), in_b = Math.floor(mid / b), in_both = Math.floor(mid / both);
        const count = in_a + in_b - in_both;  // each magical number up to mid, exactly once
        if (count >= n) {
            hi = mid;  // enough: the answer is mid or below
        } else {
            lo = mid + 1;  // too few: the answer is above mid
        }
    }
    return lo % MOD;
}
