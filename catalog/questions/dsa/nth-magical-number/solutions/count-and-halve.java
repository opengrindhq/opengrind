class Solution {
    public int nthMagicalNumber(int n, int a, int b) {
        final long MOD = 1_000_000_007L;
        long both = (long) a / gcd(a, b) * b;  // the smallest number both divide
        // The first n multiples of the smaller number are all magical, so the answer is never above the nth.
        long lo = 1, hi = (long) n * Math.min(a, b);
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            long in_a = mid / a, in_b = mid / b, in_both = mid / both;
            long count = in_a + in_b - in_both;  // each magical number up to mid, exactly once
            if (count >= n) {
                hi = mid;  // enough: the answer is mid or below
            } else {
                lo = mid + 1;  // too few: the answer is above mid
            }
        }
        return (int) (lo % MOD);
    }

    private static long gcd(long x, long y) {
        while (y != 0) {
            long t = x % y;
            x = y;
            y = t;
        }
        return x;
    }
}
