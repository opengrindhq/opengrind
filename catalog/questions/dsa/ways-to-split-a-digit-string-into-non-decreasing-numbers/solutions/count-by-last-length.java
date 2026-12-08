class Solution {
    public int numberOfCombinations(String num) {
        final long MOD = 1_000_000_007L;
        int n = num.length();
        // upto[end][len]: the splits of num[0..end) whose last number has at most len digits.
        long[][] upto = new long[n + 1][];
        upto[0] = new long[]{0};
        for (int end = 1; end <= n; end++) {
            long[] row = new long[end + 1];
            long total = 0;
            for (int len = 1; len <= end; len++) {
                int start = end - len;
                long ways = 0;
                if (num.charAt(start) != '0') {
                    if (start == 0) {
                        ways = 1;
                    } else if (len > start) {
                        ways = upto[start][start];
                    } else {
                        long[] prev = upto[start];
                        ways = prev[len - 1];
                        long same = ((prev[len] - ways) % MOD + MOD) % MOD;
                        if (same != 0
                                && num.substring(start - len, start).compareTo(num.substring(start, end)) <= 0) {
                            ways += same;
                        }
                    }
                }
                total += ways;
                row[len] = total % MOD;
            }
            upto[end] = row;
        }
        return (int) upto[n][n];
    }
}
