class Solution {
    public int beautifulPartitions(String s, int k, int minLength) {
        final long MOD = 1000000007L;
        int n = s.length();
        long[] ways = new long[n + 1];
        ways[0] = 1;
        for (int piece = 0; piece < k; piece++) {
            // prefix[i]: the sum of ways[a] over starts a < i whose digit is prime.
            long[] prefix = new long[n + 1];
            for (int a = 0; a < n; a++)
                prefix[a + 1] = (prefix[a] + (isPrime(s.charAt(a)) ? ways[a] : 0)) % MOD;
            long[] next = new long[n + 1];
            for (int i = minLength; i <= n; i++)
                if (!isPrime(s.charAt(i - 1))) next[i] = prefix[i - minLength + 1];
            ways = next;
        }
        return (int) ways[n];
    }

    private boolean isPrime(char c) {
        return c == '2' || c == '3' || c == '5' || c == '7';
    }
}
