class Solution {
    public int minFlipsMonoIncr(String s) {
        int n = s.length();
        int best = n;
        for (int edge = 0; edge <= n; edge++) {
            // Every 1 before the edge flips to 0, and every 0 from the edge on flips to 1.
            int onesBefore = 0;
            int zerosAfter = 0;
            for (int i = 0; i < n; i++) {
                if (i < edge && s.charAt(i) == '1') {
                    onesBefore++;
                }
                if (i >= edge && s.charAt(i) == '0') {
                    zerosAfter++;
                }
            }
            int cost = onesBefore + zerosAfter;
            best = Math.min(best, cost);
        }
        return best;
    }
}
