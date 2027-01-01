class Solution {
    public int longestContinuousSubstring(String s) {
        int best = 0;
        int run = 0;
        for (int i = 0; i < s.length(); i++) {
            int step = i > 0 ? s.charAt(i) - s.charAt(i - 1) : 0; // the first letter has none before it
            if (step == 1) {
                run++;
            } else {
                run = 1;
            }
            best = Math.max(best, run);
        }
        return best;
    }
}
