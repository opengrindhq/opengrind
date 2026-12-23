class Solution {
    public boolean isSubsequence(String s, String t) {
        int n = s.length(), m = t.length();
        // lcs[i][j]: the most letters shared, in order, by the first i letters of s and the first j of t.
        int[][] lcs = new int[n + 1][m + 1];
        for (int i = 1; i <= n; i++) {
            char a = s.charAt(i - 1);
            for (int j = 1; j <= m; j++) {
                char b = t.charAt(j - 1);
                int diag = lcs[i - 1][j - 1], up = lcs[i - 1][j], left = lcs[i][j - 1];
                int most;
                if (a == b) {
                    most = diag + 1;
                } else {
                    most = Math.max(up, left);
                }
                lcs[i][j] = most;
            }
        }
        return lcs[n][m] == n;
    }
}
