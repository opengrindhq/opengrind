class Solution {
    private static final long MOD = 1_000_000_007L;

    // How many walks from cell pos, with left steps still to make, end on cell 0.
    private long walk(int pos, int left, int arrLen) {
        if (left == 0) return pos == 0 ? 1 : 0;
        long stayed = walk(pos, left - 1, arrLen);
        long wentLeft = 0;
        if (pos > 0) wentLeft = walk(pos - 1, left - 1, arrLen);
        long wentRight = 0;
        if (pos + 1 < arrLen) wentRight = walk(pos + 1, left - 1, arrLen);
        long ways = (stayed + wentLeft + wentRight) % MOD;
        return ways;
    }

    public int numWays(int steps, int arrLen) {
        long answer = walk(0, steps, arrLen);
        return (int) answer;
    }
}
