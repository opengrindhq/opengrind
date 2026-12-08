class Solution {
    public int maxXsAfterFlip(String s) {
        int total = 0;
        for (int i = 0; i < s.length(); i++) if (s.charAt(i) == 'X') total++;
        int best = -1000000000, cur = 0;
        for (int i = 0; i < s.length(); i++) {
            int v = s.charAt(i) == 'Y' ? 1 : -1;
            cur = Math.max(cur + v, v);
            best = Math.max(best, cur);
        }
        return total + best;
    }
}
