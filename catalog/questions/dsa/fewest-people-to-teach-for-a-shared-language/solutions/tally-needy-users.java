class Solution {
    public int minimumTeachings(int n, int[][] languages, int[][] friendships) {
        int m = languages.length;
        // knows[i][l] is true when user i + 1 knows language l.
        boolean[][] knows = new boolean[m][n + 1];
        for (int i = 0; i < m; i++) {
            for (int l : languages[i]) knows[i][l] = true;
        }
        // A friendship with no shared language needs both friends taught, so each of them is counted once.
        boolean[] needy = new boolean[m];
        for (int[] f : friendships) {
            int a = f[0] - 1, b = f[1] - 1;
            boolean shared = false;
            for (int l = 1; l <= n && !shared; l++) {
                shared = knows[a][l] && knows[b][l];
            }
            if (!shared) {
                needy[a] = true;
                needy[b] = true;
            }
        }
        // Teaching one language costs the needy users who do not know it.
        int best = m + 1;
        for (int lang = 1; lang <= n; lang++) {
            int cost = 0;
            for (int i = 0; i < m; i++) {
                if (needy[i] && !knows[i][lang]) cost++;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
