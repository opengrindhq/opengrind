class Solution {
    public int maxDiff(String s) {
        int cur = s.charAt(0) == '0' ? 1 : -1;
        int best = cur;
        for (int i = 1; i < s.length(); i++) {
            int step = s.charAt(i) == '0' ? 1 : -1;
            cur = Math.max(step, cur + step);
            best = Math.max(best, cur);
        }
        return best;
    }
}
