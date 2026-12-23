class Solution {
    public boolean isMatch(String s, String p) {
        int m = s.length(), n = p.length();
        // ok[i][j]: does s from i onward match p from j onward?
        boolean[][] ok = new boolean[m + 1][n + 1];
        ok[m][n] = true;
        for (int i = m; i >= 0; i--) {
            for (int j = n - 1; j >= 0; j--) {
                boolean first = i < m && (p.charAt(j) == s.charAt(i) || p.charAt(j) == '.');
                boolean matches;
                if (j + 1 < n && p.charAt(j + 1) == '*') {
                    boolean skip = ok[i][j + 2]; // zero copies
                    boolean take = !skip && first && ok[i + 1][j]; // one more copy, same star
                    matches = skip || take;
                } else {
                    matches = first && ok[i + 1][j + 1];
                }
                ok[i][j] = matches;
            }
        }
        return ok[0][0];
    }
}
