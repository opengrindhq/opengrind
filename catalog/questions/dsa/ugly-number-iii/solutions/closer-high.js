function nthUglyNumber(n, a, b, c) {
    const gcd = (x, y) => {
        while (y !== 0) {
            [x, y] = [y, x % y];
        }
        return x;
    };
    const lcm = (x, y) => (x / gcd(x, y)) * y;
    // Values above 2^53 are approximate, but they are far above every mid, so they count as zero.
    const ab = lcm(a, b), ac = lcm(a, c), bc = lcm(b, c), abc = lcm(ab, c);
    // The first n multiples of the smallest number are all ugly, so the answer is never above the nth.
    let lo = 1, hi = n * Math.min(a, b, c);
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const singles = Math.floor(mid / a) + Math.floor(mid / b) + Math.floor(mid / c);
        const pairs = Math.floor(mid / ab) + Math.floor(mid / ac) + Math.floor(mid / bc);
        const triple = Math.floor(mid / abc);
        const count = singles - pairs + triple;  // each ugly number up to mid, exactly once
        if (count >= n) {
            hi = mid;  // enough: the answer is mid or below
        } else {
            lo = mid + 1;  // too few: the answer is above mid
        }
    }
    return lo;
}
