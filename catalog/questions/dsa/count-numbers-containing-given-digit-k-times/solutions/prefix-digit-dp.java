class Solution {
    public int countDigitTimes(int low, int high, int digit, int times) {
        long upToHigh = countUpTo(high, digit, times);
        long belowLow = countUpTo(low - 1, digit, times);
        return (int) (upToHigh - belowLow);
    }

    private long countUpTo(int limit, int digit, int times) {
        String s = Integer.toString(limit);
        long[] memo = new long[s.length() * (times + 1) * 4];
        Arrays.fill(memo, -1L);
        return go(s, 0, 0, false, true, digit, times, memo);
    }

    // How many ways the places from pos on can finish a matching number.
    // used: copies of digit so far. begun: a non-zero digit has appeared.
    // tight: the digits so far are still the same as the limit's.
    private long go(String s, int pos, int used, boolean begun, boolean tight, int digit, int times, long[] memo) {
        if (used > times) return 0;
        if (pos == s.length()) return (begun && used == times) ? 1 : 0;
        int key = ((pos * (times + 1) + used) * 2 + (begun ? 1 : 0)) * 2 + (tight ? 1 : 0);
        if (memo[key] >= 0) return memo[key];
        int top = tight ? s.charAt(pos) - '0' : 9;
        long ways = 0;
        for (int d = 0; d <= top; d++) {
            // A 0 before the number has begun is not one of its digits, so it is never a copy.
            boolean nextBegun = begun || d > 0;
            int nextUsed = used + (d == digit && nextBegun ? 1 : 0);
            ways += go(s, pos + 1, nextUsed, nextBegun, tight && d == top, digit, times, memo);
        }
        memo[key] = ways;
        return ways;
    }
}
