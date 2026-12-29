class Solution {
    // Added to gap, so that a negative one can be an index.
    private static final int OFFSET = 10;

    public int numberOfBeautifulIntegers(int low, int high, int k) {
        long upToHigh = countUpTo(high, k);
        long belowLow = countUpTo(low - 1, k);
        return (int) (upToHigh - belowLow);
    }

    private long countUpTo(int limit, int k) {
        if (limit <= 0) {
            return 0;
        }
        String text = Integer.toString(limit);
        int[] digits = new int[text.length()];
        for (int i = 0; i < digits.length; i++) {
            digits[i] = text.charAt(i) - '0';
        }
        // memo[pos][rem][gap + OFFSET][begun], -1 where nothing is stored yet.
        long[][][][] memo = new long[digits.length + 1][k][2 * OFFSET + 1][2];
        for (long[][][] byRem : memo) {
            for (long[][] byGap : byRem) {
                for (long[] byBegun : byGap) {
                    Arrays.fill(byBegun, -1);
                }
            }
        }
        return go(digits, k, memo, 0, 0, 0, false, true);
    }

    // How many ways the places from pos on can finish a beautiful number.
    // rem: what the start leaves when divided by k. gap: its even digits minus its odd ones.
    // begun: a non-zero digit has appeared. tight: the start still matches limit.
    private long go(int[] digits, int k, long[][][][] memo, int pos, int rem, int gap,
                    boolean begun, boolean tight) {
        if (pos == digits.length) {
            return (begun && gap == 0 && rem == 0) ? 1 : 0;
        }
        long[] stored = memo[pos][rem][gap + OFFSET];
        int begunIndex = begun ? 1 : 0;
        boolean seen = !tight && stored[begunIndex] >= 0;
        if (seen) {
            return stored[begunIndex];
        }
        int top = tight ? digits[pos] : 9;
        long total = 0;
        for (int d = 0; d <= top; d++) {
            boolean stillTight = tight && d == top;
            if (!begun && d == 0) {
                total += go(digits, k, memo, pos + 1, 0, 0, false, stillTight);
            } else {
                int step = (d % 2 == 0) ? 1 : -1;
                total += go(digits, k, memo, pos + 1, (rem * 10 + d) % k, gap + step, true, stillTight);
            }
        }
        long ways = total;
        if (!tight) {
            stored[begunIndex] = ways;
        }
        return ways;
    }
}
