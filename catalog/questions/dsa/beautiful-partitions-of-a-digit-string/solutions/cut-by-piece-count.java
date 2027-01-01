class Solution {
    public int beautifulPartitions(String s, int k, int minLength) {
        final long MOD = 1000000007L;
        int n = s.length();
        // ways[i]: ways to split the first i digits into the pieces counted so far.
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int piece = 1; piece <= k; piece++) {
            long[] before = ways;
            // prefix[i]: the sum of before[start] over starts below i whose digit is prime.
            long[] prefix = new long[n + 1];
            for (int start = 0; start < n; start++)
                prefix[start + 1] = (prefix[start] + (isPrime(s.charAt(start)) ? before[start] : 0)) % MOD;
            ways = new long[n + 1];
            for (int end = minLength; end <= n; end++) {
                if (!isPrime(s.charAt(end - 1))) {
                    // A later start would leave this piece shorter than minLength.
                    int lastStart = end - minLength;
                    long total = prefix[lastStart + 1];
                    ways[end] = total;
                }
            }
        }
        return (int) ways[n];
    }

    private boolean isPrime(char c) {
        return c == '2' || c == '3' || c == '5' || c == '7';
    }
}
