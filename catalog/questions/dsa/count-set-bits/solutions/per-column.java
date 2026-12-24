class Solution {
    public int countSetBits(int n) {
        long total = 0;
        long rows = (long) n + 1; // the numbers 0 to n; 0 adds no ones
        for (int b = 0; (1L << b) <= n; b++) {
            long p = 1L << b;
            long period = p * 2; // p zeros, then p ones
            long whole = rows / period;
            long leftover = rows % period;
            long extra = Math.max(0, leftover - p); // the leftover rows start with p zeros
            long ones = whole * p + extra;
            total += ones;
        }
        return (int) (total % 1000000007L);
    }
}
