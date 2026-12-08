class Solution {
    private static final int OFFSET = 10;

    public int numberOfBeautifulIntegers(int low, int high, int k) {
        return (int) (countUpTo(high, k) - countUpTo(low - 1, k));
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
        long[][][][] memo = new long[digits.length + 1][k][2 * OFFSET + 1][2];
        for (long[][][] a : memo) {
            for (long[][] b : a) {
                for (long[] c : b) {
                    Arrays.fill(c, -1);
                }
            }
        }
        return go(digits, k, memo, 0, 0, 0, false, true);
    }

    private long go(int[] digits, int k, long[][][][] memo, int pos, int rem, int balance,
                    boolean started, boolean tight) {
        if (pos == digits.length) {
            return (started && balance == 0 && rem == 0) ? 1 : 0;
        }
        int startedIndex = started ? 1 : 0;
        if (!tight && memo[pos][rem][balance + OFFSET][startedIndex] >= 0) {
            return memo[pos][rem][balance + OFFSET][startedIndex];
        }
        int top = tight ? digits[pos] : 9;
        long total = 0;
        for (int d = 0; d <= top; d++) {
            boolean stillTight = tight && d == top;
            if (!started && d == 0) {
                total += go(digits, k, memo, pos + 1, 0, 0, false, stillTight);
            } else {
                int step = (d % 2 == 0) ? 1 : -1;
                total += go(digits, k, memo, pos + 1, (rem * 10 + d) % k, balance + step, true, stillTight);
            }
        }
        if (!tight) {
            memo[pos][rem][balance + OFFSET][startedIndex] = total;
        }
        return total;
    }
}
