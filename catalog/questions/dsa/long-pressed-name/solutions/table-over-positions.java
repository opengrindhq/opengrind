class Solution {
    public boolean isLongPressedName(String name, String typed) {
        int n = name.length(), m = typed.length();
        // ok[i][j]: the first i name letters can give the first j typed letters.
        boolean[][] ok = new boolean[n + 1][m + 1];
        ok[0][0] = true;
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= m; j++) {
                char letter = typed.charAt(j - 1);
                if (name.charAt(i - 1) == letter) {
                    boolean first = ok[i - 1][j - 1]; // this letter is the first one from its key press
                    boolean held = ok[i][j - 1]; // the key was already down
                    boolean can = first || held;
                    ok[i][j] = can;
                }
            }
        }
        return ok[n][m];
    }
}
