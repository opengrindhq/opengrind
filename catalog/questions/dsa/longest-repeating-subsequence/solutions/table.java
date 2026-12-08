class Solution {
    public int longestRepeatingSubsequence(String text) {
        int n = text.length();
        int[][] best = new int[n + 1][n + 1];
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= n; j++) {
                if (i != j && text.charAt(i - 1) == text.charAt(j - 1)) {
                    best[i][j] = best[i - 1][j - 1] + 1;
                } else {
                    best[i][j] = Math.max(best[i - 1][j], best[i][j - 1]);
                }
            }
        }
        return best[n][n];
    }
}
