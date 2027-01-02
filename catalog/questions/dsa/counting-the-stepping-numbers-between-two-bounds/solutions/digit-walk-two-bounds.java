class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countSteppingNumbers(String low, String high) {
        // The range includes both ends, so low is added back when it is stepping itself.
        long upToHigh = countUpTo(high);
        long upToLow = countUpTo(low);
        int addBack = isStepping(low) ? 1 : 0;
        long answer = upToHigh - upToLow + addBack;
        return (int) (((answer % MOD) + MOD) % MOD);
    }

    private boolean isStepping(String text) {
        for (int i = 0; i + 1 < text.length(); i++) {
            if (Math.abs(text.charAt(i) - text.charAt(i + 1)) != 1) {
                return false;
            }
        }
        return true;
    }

    // Stepping numbers from 1 up to bound, both included.
    private long countUpTo(String bound) {
        long[] memo = new long[(bound.length() + 1) * 44];
        Arrays.fill(memo, -1);
        return walk(bound, 0, -1, true, false, memo);
    }

    // last is the digit placed before pos (-1 if none yet). tight means the digits so far equal the bound.
    private long walk(String bound, int pos, int last, boolean tight, boolean started, long[] memo) {
        int n = bound.length();
        if (pos == n) {
            return started ? 1 : 0;
        }
        int key = ((pos * 11 + (last + 1)) * 2 + (tight ? 1 : 0)) * 2 + (started ? 1 : 0);
        if (memo[key] >= 0) {
            return memo[key];
        }
        int top = tight ? bound.charAt(pos) - '0' : 9;
        long total = 0;
        for (int d = 0; d <= top; d++) {
            boolean stillTight = tight && d == top;
            if (!started) {
                if (d == 0) {
                    total += walk(bound, pos + 1, -1, stillTight, false, memo);
                } else {
                    total += walk(bound, pos + 1, d, stillTight, true, memo);
                }
            } else if (Math.abs(d - last) == 1) {
                total += walk(bound, pos + 1, d, stillTight, true, memo);
            }
        }
        total %= MOD;
        memo[key] = total;
        return total;
    }
}
