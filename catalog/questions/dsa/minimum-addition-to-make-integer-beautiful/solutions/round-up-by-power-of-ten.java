class Solution {
    public long makeIntegerBeautiful(long n, int target) {
        for (long p = 1;; p *= 10) {
            // Smallest multiple of p that is at least n.
            long m = (n + p - 1) / p * p;
            long digits = 0;
            for (long v = m; v > 0; v /= 10) digits += v % 10;
            if (digits <= target) return m - n;
        }
    }
}
