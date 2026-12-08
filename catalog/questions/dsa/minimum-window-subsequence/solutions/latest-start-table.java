class Solution {
    public String minWindowSubsequence(String s1, String s2) {
        int n = s1.length(), m = s2.length();
        // best[j]: the latest start in s1 of a match of the first j letters of s2, or -1 if none yet.
        int[] best = new int[m + 1];
        Arrays.fill(best, -1);
        int bestLen = -1, bestStart = -1;
        for (int i = 0; i < n; i++) {
            best[0] = i;
            // Go backwards so best[j - 1] still holds the value from before this letter.
            for (int j = m; j >= 1; j--) {
                if (s1.charAt(i) != s2.charAt(j - 1) || best[j - 1] < 0) continue;
                if (j == m) {
                    int start = best[m - 1], len = i - start + 1;
                    if (bestLen < 0 || len < bestLen || (len == bestLen && start < bestStart)) {
                        bestLen = len;
                        bestStart = start;
                    }
                }
                best[j] = Math.max(best[j], best[j - 1]);
            }
        }
        return bestLen < 0 ? "" : s1.substring(bestStart, bestStart + bestLen);
    }
}
