class Solution {
    public int beautifulPartitions(String s, int k, int minLength) {
        final long MOD = 1000000007L;
        int n = s.length();
        // ways[i]: ways to split the first i digits into the pieces counted so far.
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int piece = 1; piece <= k; piece++) {
            long[] before = ways;
            ways = new long[n + 1];
            // This many pieces can't end before piece * minLength digits.
            for (long end = (long) piece * minLength; end <= n; end++) {
                int lastStart = (int) end - minLength;
                long total = 0;
                if (!isPrime(s.charAt((int) end - 1))) {
                    for (int start = 0; start <= lastStart; start++)
                        if (isPrime(s.charAt(start))) total += before[start];
                }
                ways[(int) end] = total % MOD;
            }
        }
        return (int) ways[n];
    }

    private boolean isPrime(char c) {
        return c == '2' || c == '3' || c == '5' || c == '7';
    }
}
