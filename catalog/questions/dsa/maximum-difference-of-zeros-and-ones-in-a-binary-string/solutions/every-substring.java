class Solution {
    public int maxDiff(String s) {
        int n = s.length();
        int best = -n;  // the lowest score a substring can have
        for (int start = 0; start < n; start++) {
            int score = 0;
            for (int end = start; end < n; end++) {
                int worth = s.charAt(end) == '0' ? 1 : -1;
                score += worth;  // the substring from start to end
                best = Math.max(best, score);
            }
        }
        return best;
    }
}
