class Solution {
    public int unhappyFriends(int n, int[][] preferences, int[][] pairs) {
        int[] partner = new int[n];
        for (int[] pair : pairs) {
            partner[pair[0]] = pair[1];
            partner[pair[1]] = pair[0];
        }
        // rank[u][v] is where v sits in u's list. Smaller means u likes v more.
        int[][] rank = new int[n][n];
        for (int u = 0; u < n; u++) {
            for (int position = 0; position < preferences[u].length; position++) {
                rank[u][preferences[u][position]] = position;
            }
        }
        int unhappy = 0;
        for (int x = 0; x < n; x++) {
            for (int u : preferences[x]) {
                if (u == partner[x]) break;
                if (rank[u][x] < rank[u][partner[u]]) {
                    unhappy++;
                    break;
                }
            }
        }
        return unhappy;
    }
}
