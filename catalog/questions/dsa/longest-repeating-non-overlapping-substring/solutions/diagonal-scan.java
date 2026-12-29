class Solution {
    public String longestRepeatApart(String s) {
        int n = s.length();
        int bestLen = 0, bestStart = 0;
        for (int d = 1; d < n; d++) {
            int run = 0;
            for (int i = 0; i < n - d; i++) {
                int j = i + d;
                if (s.charAt(i) == s.charAt(j)) {
                    run++;
                    int k = Math.min(run, d);  // longer copies, only d apart, would overlap
                    if (k > bestLen) {
                        bestLen = k;
                        bestStart = i - k + 1;
                    }
                } else {
                    run = 0;
                }
            }
        }
        return bestLen > 0 ? s.substring(bestStart, bestStart + bestLen) : "-1";
    }
}
