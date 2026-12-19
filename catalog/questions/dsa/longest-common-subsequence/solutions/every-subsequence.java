class Solution {
    // Walk big once, matching the letters of small in order.
    private boolean isSubsequence(String small, String big) {
        int at = 0;
        for (char letter : big.toCharArray()) {
            if (at < small.length() && small.charAt(at) == letter) {
                at++;
            }
        }
        return at == small.length();
    }

    public int longestCommonSubsequence(String text1, String text2) {
        int m = text1.length();
        int best = 0;
        // Each bit of mask says whether that letter of text1 is kept.
        for (long mask = 0; mask < (1L << m); mask++) {
            StringBuilder built = new StringBuilder();
            for (int i = 0; i < m; i++) {
                if ((mask >> i & 1) == 1) {
                    built.append(text1.charAt(i));
                }
            }
            String kept = built.toString();
            // Only a longer choice can beat best, so a shorter one is not checked.
            if (kept.length() > best && isSubsequence(kept, text2)) {
                best = kept.length();
            }
        }
        return best;
    }
}
