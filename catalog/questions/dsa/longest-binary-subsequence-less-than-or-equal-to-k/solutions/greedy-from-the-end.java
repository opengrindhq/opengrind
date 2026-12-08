class Solution {
    public int longestSubsequence(String s, int k) {
        int kept = 0;
        long value = 0;
        for (int i = s.length() - 1; i >= 0; i--) {
            if (s.charAt(i) == '0') {
                // A zero adds length and no value, so it is always kept.
                kept++;
            } else if (kept < 31 && value + (1L << kept) <= k) {
                // A one kept now is worth two to the power of the characters kept after it.
                value += 1L << kept;
                kept++;
            }
        }
        return kept;
    }
}
