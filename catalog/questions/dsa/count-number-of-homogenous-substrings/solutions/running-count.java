class Solution {
    public int countHomogenous(String s) {
        final long MOD = 1_000_000_007L;
        long total = 0, run = 0;  // run: how many uniform substrings end at the current letter
        for (int i = 0; i < s.length(); i++) {
            run = (i > 0 && s.charAt(i) == s.charAt(i - 1)) ? run + 1 : 1;
            total = (total + run) % MOD;
        }
        return (int) total;
    }
}
