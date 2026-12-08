class Solution {
    public int countSetBits(int n) {
        long total = 0;
        long big = (long) n + 1;
        for (int b = 0; (1L << b) <= n; b++) {
            long p = 1L << b;
            long period = p * 2;
            total += (big / period) * p + Math.max(0, big % period - p);
        }
        return (int) (total % 1000000007L);
    }
}
