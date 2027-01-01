class Solution {
    public int longestSemiRepetitiveSubstring(String s) {
        int best = 1, start = 0, lastRepeat = -1;
        for (int end = 1; end < s.length(); end++) {
            if (s.charAt(end) == s.charAt(end - 1)) {
                if (lastRepeat != -1) {
                    // Two repeats is one too many: keep only the older repeat's second digit.
                    start = lastRepeat;
                }
                lastRepeat = end;
            }
            int length = end - start + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
