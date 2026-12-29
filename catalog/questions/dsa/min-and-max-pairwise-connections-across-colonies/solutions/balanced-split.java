class Solution {
    public long[] minMaxConnections(int m, int n) {
        // Fewest: r colonies hold q + 1 houses, the other n - r hold q.
        long q = m / n, r = m % n;
        long lo = r * ((q + 1) * q / 2) + (n - r) * (q * (q - 1) / 2);
        // Most: n - 1 colonies hold one house, and one colony holds the rest.
        long big = m - n + 1;
        long hi = big * (big - 1) / 2;
        return new long[]{lo, hi};
    }
}
