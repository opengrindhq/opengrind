class Solution {
    public int longestContinuousSubstring(String s) {
        int best = 0;
        int run = 0;
        for (int i = 0; i < s.length(); i++) {
            if (i > 0 && s.charAt(i) - s.charAt(i - 1) == 1) {
                run++;
            } else {
                run = 1;
            }
            best = Math.max(best, run);
        }
        return best;
    }
}
