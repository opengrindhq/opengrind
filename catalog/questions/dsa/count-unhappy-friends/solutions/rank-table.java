class Solution {
    public int unhappyFriends(int n, int[][] preferences, int[][] pairs) {
        int[] partner = new int[n];
        for (int[] pair : pairs) {
            partner[pair[0]] = pair[1];
            partner[pair[1]] = pair[0];
        }
        // rank[person][other] is where other sits in person's list. Smaller means liked more.
        int[][] rank = new int[n][n];
        for (int person = 0; person < n; person++) {
            for (int place = 0; place < preferences[person].length; place++) {
                rank[person][preferences[person][place]] = place;
            }
        }
        int unhappy = 0;
        for (int x = 0; x < n; x++) {
            // Only the people x ranks above its partner are worth checking.
            for (int u : preferences[x]) {
                if (u == partner[x]) break;
                int xRank = rank[u][x];
                int partnerRank = rank[u][partner[u]];
                if (xRank < partnerRank) {  // u would rather be with x too
                    unhappy++;
                    break;
                }
            }
        }
        return unhappy;
    }
}
