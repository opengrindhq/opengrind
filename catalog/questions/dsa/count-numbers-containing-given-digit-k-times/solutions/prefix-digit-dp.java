class Solution {
    public int countDigitTimes(int low, int high, int digit, int times) {
        return (int) (countUpTo(high, digit, times) - countUpTo(low - 1, digit, times));
    }

    private long countUpTo(int n, int digit, int times) {
        String s = Integer.toString(n);
        long[] memo = new long[(s.length() + 1) * (times + 1) * 4];
        Arrays.fill(memo, -1L);
        return go(s, 0, 0, true, false, digit, times, memo);
    }

    private long go(String s, int pos, int seen, boolean tight, boolean started, int digit, int times, long[] memo) {
        if (seen > times) return 0;
        if (pos == s.length()) return (started && seen == times) ? 1 : 0;
        int idx = ((pos * (times + 1) + seen) * 2 + (tight ? 1 : 0)) * 2 + (started ? 1 : 0);
        if (memo[idx] >= 0) return memo[idx];
        int limit = tight ? s.charAt(pos) - '0' : 9;
        long total = 0;
        for (int d = 0; d <= limit; d++) {
            boolean nextTight = tight && d == limit;
            if (!started && d == 0) total += go(s, pos + 1, seen, nextTight, false, digit, times, memo);
            else total += go(s, pos + 1, seen + (d == digit ? 1 : 0), nextTight, true, digit, times, memo);
        }
        memo[idx] = total;
        return total;
    }
}
