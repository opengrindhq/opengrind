class Solution {
    public int knightDialer(int n) {
        final long MOD = 1_000_000_007L;
        // The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
        int[][] moves = {{4, 6}, {6, 8}, {7, 9}, {4, 8}, {0, 3, 9}, {}, {0, 1, 7}, {2, 6}, {1, 3}, {2, 4}};
        long[] ways = new long[10];
        Arrays.fill(ways, 1);  // how many numbers end on each digit: one each at length 1
        for (int jump = 1; jump < n; jump++) {
            long[] after = new long[10];
            for (int digit = 0; digit < 10; digit++) {
                long arriving = 0;
                for (int source : moves[digit]) {
                    arriving = (arriving + ways[source]) % MOD;
                }
                after[digit] = arriving;
            }
            ways = after;
        }
        long total = 0;
        for (long count : ways) total = (total + count) % MOD;
        return (int) total;
    }
}
