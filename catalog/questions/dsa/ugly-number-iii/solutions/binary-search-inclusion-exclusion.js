function nthUglyNumber(n, a, b, c) {
    const gcd = (x, y) => {
        while (y !== 0) {
            [x, y] = [y, x % y];
        }
        return x;
    };
    const lcm = (x, y) => (x / gcd(x, y)) * y;
    const ab = lcm(a, b), ac = lcm(a, c), bc = lcm(b, c), abc = lcm(ab, c);
    // Products above 2^53 are approximate, but they are far above the bound, so they count as zero.
    const count = (x) => Math.floor(x / a) + Math.floor(x / b) + Math.floor(x / c)
        - Math.floor(x / ab) - Math.floor(x / ac) - Math.floor(x / bc) + Math.floor(x / abc);
    let lo = 1, hi = 2000000000;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (count(mid) >= n) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
