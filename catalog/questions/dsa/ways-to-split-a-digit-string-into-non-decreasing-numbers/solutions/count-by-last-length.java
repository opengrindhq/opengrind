class Solution {
    public int numberOfCombinations(String num) {
        final long MOD = 1_000_000_007L;
        int n = num.length();
        // upto[end][length]: the splits of num[0..end) whose last number has at most length digits.
        long[][] upto = new long[n + 1][];
        upto[0] = new long[]{0};
        for (int end = 1; end <= n; end++) {
            long[] row = new long[end + 1];
            long total = 0;
            for (int length = 1; length <= end; length++) {
                int start = end - length;
                long ways = 0;
                if (num.charAt(start) != '0') {
                    if (start == 0) {
                        ways = 1;
                    } else {
                        long[] prev = upto[start];
                        if (length > start) {
                            // Every number before this one is shorter, so every split of that text counts.
                            ways = prev[start];
                        } else {
                            // Shorter numbers before it always count. The one of the same length counts if it is not larger.
                            long shorter = prev[length - 1];
                            long same = ((prev[length] - shorter) % MOD + MOD) % MOD;
                            ways = shorter;
                            if (same != 0) {
                                String before = num.substring(start - length, start);
                                String last = num.substring(start, end);
                                if (before.compareTo(last) <= 0) {
                                    ways += same;
                                }
                            }
                        }
                    }
                }
                total += ways;
                row[length] = total % MOD;
            }
            upto[end] = row;
        }
        return (int) upto[n][n];
    }
}
