class Solution {
    public int knightDialer(int n) {
        final long MOD = 1_000_000_007L;
        // The digits the knight can jump to from each digit.
        int[][] moves = {{4, 6}, {6, 8}, {7, 9}, {4, 8}, {0, 3, 9}, {}, {0, 1, 7}, {2, 6}, {1, 3}, {2, 4}};
        long[] ways = new long[10];
        Arrays.fill(ways, 1);
        for (int step = 1; step < n; step++) {
            long[] next = new long[10];
            for (int digit = 0; digit < 10; digit++) {
                for (int from : moves[digit]) {
                    next[digit] = (next[digit] + ways[from]) % MOD;
                }
            }
            ways = next;
        }
        long total = 0;
        for (long w : ways) total = (total + w) % MOD;
        return (int) total;
    }
}
