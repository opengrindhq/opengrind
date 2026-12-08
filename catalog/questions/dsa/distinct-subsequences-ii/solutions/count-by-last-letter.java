class Solution {
    public int distinctSubsequences(String s) {
        final long MOD = 1_000_000_007L;
        long[] ends = new long[26];
        for (int i = 0; i < s.length(); i++) {
            long total = 0;
            for (long e : ends) total += e;
            ends[s.charAt(i) - 'a'] = (total + 1) % MOD;
        }
        long answer = 0;
        for (long e : ends) answer += e;
        return (int) (answer % MOD);
    }
}
