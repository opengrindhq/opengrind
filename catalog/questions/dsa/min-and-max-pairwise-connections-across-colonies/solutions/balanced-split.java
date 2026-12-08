class Solution {
    public long[] minMaxConnections(int m, int n) {
        long q = m / n, r = m % n;
        long lo = r * ((q + 1) * q / 2) + (n - r) * (q * (q - 1) / 2);
        long big = m - n + 1;
        long hi = big * (big - 1) / 2;
        return new long[]{lo, hi};
    }
}
