class Solution {
    public int distinctSubsequences(String s) {
        final long MOD = 1_000_000_007L;
        // ends[k] is how many different strings so far end with letter k (a is 0).
        long[] ends = new long[26];
        for (int i = 0; i < s.length(); i++) {
            int k = s.charAt(i) - 'a';
            long total = 1; // the empty string
            for (long e : ends) total += e;
            total %= MOD;
            // Each of them gains this letter. That makes every string ending in it, the old ones
            // included, so the old count is replaced.
            ends[k] = total;
        }
        long answer = 0;
        for (long e : ends) answer += e;
        return (int) (answer % MOD);
    }
}
