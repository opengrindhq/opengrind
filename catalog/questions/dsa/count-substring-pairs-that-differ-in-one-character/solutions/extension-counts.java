class Solution {
    public int countSubstrings(String s, String t) {
        int n = s.length(), m = t.length();
        // before[i][j]: how many letters match directly left of s[i] and t[j].
        int[][] before = new int[n + 1][m + 1];
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= m; j++) {
                if (s.charAt(i - 1) == t.charAt(j - 1)) {
                    before[i][j] = before[i - 1][j - 1] + 1;
                }
            }
        }
        // after[i][j]: how many letters match starting at s[i] and t[j].
        int[][] after = new int[n + 1][m + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                if (s.charAt(i) == t.charAt(j)) {
                    after[i][j] = after[i + 1][j + 1] + 1;
                }
            }
        }
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                if (s.charAt(i) != t.charAt(j)) {
                    int starts = before[i][j] + 1;       // begin at the difference, or up to before[i][j] letters earlier
                    int ends = after[i + 1][j + 1] + 1;  // end at the difference, or that many letters later
                    int pairs = starts * ends;
                    total += pairs;
                }
            }
        }
        return total;
    }
}
