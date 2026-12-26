class Solution {
    public int nthUglyNumber(int n, int a, int b, int c) {
        long ab = lcm(a, b), ac = lcm(a, c), bc = lcm(b, c), abc = lcm(ab, c);
        // The first n multiples of the smallest number are all ugly, so the answer is never above the nth.
        long lo = 1, hi = (long) n * Math.min(a, Math.min(b, c));
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            long singles = mid / a + mid / b + mid / c;
            long pairs = mid / ab + mid / ac + mid / bc;
            long triple = mid / abc;
            long count = singles - pairs + triple;  // each ugly number up to mid, exactly once
            if (count >= n) {
                hi = mid;  // enough: the answer is mid or below
            } else {
                lo = mid + 1;  // too few: the answer is above mid
            }
        }
        return (int) lo;
    }

    private static long gcd(long x, long y) {
        while (y != 0) {
            long t = x % y;
            x = y;
            y = t;
        }
        return x;
    }

    private static long lcm(long x, long y) {
        return x / gcd(x, y) * y;
    }
}
