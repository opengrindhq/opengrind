class Solution {
    public int countHomogenous(String s) {
        final long MOD = 1_000_000_007L;
        long total = 0, ending = 0;  // ending: how many uniform substrings end at the current letter
        for (int i = 0; i < s.length(); i++) {
            ending = (i > 0 && s.charAt(i) == s.charAt(i - 1)) ? ending + 1 : 1;
            total = (total + ending) % MOD;
        }
        return (int) total;
    }
}
