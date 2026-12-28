class Solution {
    public int minimumTeachings(int n, int[][] languages, int[][] friendships) {
        int m = languages.length;
        // known[i][lang] is true when user i + 1 knows that language.
        boolean[][] known = new boolean[m][n + 1];
        for (int i = 0; i < m; i++) {
            for (int lang : languages[i]) known[i][lang] = true;
        }
        // When two friends share no language, both must end up knowing the one we teach.
        boolean[] needy = new boolean[m];
        for (int[] friends : friendships) {
            int u = friends[0], v = friends[1];
            boolean shared = false;
            for (int lang = 1; lang <= n && !shared; lang++) {
                shared = known[u - 1][lang] && known[v - 1][lang];
            }
            if (!shared) {
                needy[u - 1] = true;
                needy[v - 1] = true;
            }
        }
        // Teaching a language costs one lesson for each needy user who does not know it.
        int best = m;
        for (int lang = 1; lang <= n; lang++) {
            int cost = 0;
            for (int person = 1; person <= m; person++) {
                if (needy[person - 1] && !known[person - 1][lang]) cost++;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
