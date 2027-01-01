class Solution {
    // States: 0 nothing useful yet, 1 ends in 1, 2 ends in 10, 3 found 101.
    // MOVES[state][bit] is the state after adding that bit.
    private static final int[][] MOVES = {{0, 1}, {2, 1}, {0, 3}, {3, 3}};

    public long countPatternMatches(long low, long high) {
        int bits = 1;
        while ((high >> bits) > 0) bits++;
        long[][] ways = countWays(bits);
        long upToHigh = countUpto(high, ways);
        long belowLow = countUpto(low - 1, ways);
        return upToHigh - belowLow;
    }

    // ways[k][s]: how many strings of k more bits take state s to found.
    private long[][] countWays(int bits) {
        long[][] ways = new long[bits][4];
        ways[0][3] = 1;
        for (int k = 1; k < bits; k++)
            for (int s = 0; s < 4; s++)
                ways[k][s] = ways[k - 1][MOVES[s][0]] + ways[k - 1][MOVES[s][1]];
        return ways;
    }

    private long countUpto(long n, long[][] ways) {
        long total = 0;
        int state = 0;
        for (int i = ways.length - 1; i >= 0; i--) {
            int bit = (int) ((n >> i) & 1);
            if (bit == 1) {
                // A 0 here makes a smaller number, so the i bits after it are free.
                int branch = MOVES[state][0];
                long added = ways[i][branch];
                total += added;
            }
            state = MOVES[state][bit];
        }
        if (state == 3) total++; // n itself
        return total;
    }
}
