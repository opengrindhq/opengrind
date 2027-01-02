import java.util.Arrays;

class Solution {
    public int longestSubsequence(String s, int k) {
        // best[c] is the smallest value of c kept characters taken from the end of s. Anything above k is capped.
        long cap = (long) k + 1;
        long[] best = new long[s.length() + 1];
        Arrays.fill(best, cap);
        best[0] = 0;
        int longest = 0;
        for (int i = s.length() - 1; i >= 0; i--) {
            // Go down in length so each step reads the length below it from before this character was added.
            for (int c = longest + 1; c > 0; c--) {
                // A one with c - 1 kept characters after it. No weight past 2^31 can fit.
                long weight = 1L << Math.min(c - 1, 31);
                long value = best[c - 1] + (s.charAt(i) == '1' ? weight : 0);
                if (value < best[c]) {
                    best[c] = value;
                    longest = Math.max(longest, c);
                }
            }
        }
        return longest;
    }
}
