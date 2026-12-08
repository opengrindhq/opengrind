class Solution {
    public int longestSemiRepetitiveSubstring(String s) {
        int best = 1, start = 0, lastRepeat = -1;
        for (int end = 1; end < s.length(); end++) {
            if (s.charAt(end) == s.charAt(end - 1)) {
                if (lastRepeat != -1) {
                    // The older repeat must leave the window before the newer one can stay.
                    start = lastRepeat;
                }
                lastRepeat = end;
            }
            best = Math.max(best, end - start + 1);
        }
        return best;
    }
}
