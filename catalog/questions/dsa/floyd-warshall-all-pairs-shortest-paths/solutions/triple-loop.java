class Solution {
    public int[][] allPairsDistances(int[][] matrix) {
        final int INF = 1000000000;
        int n = matrix.length;
        int[][] dist = new int[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == j) dist[i][j] = 0;
                else dist[i][j] = matrix[i][j] == -1 ? INF : matrix[i][j];
            }
        }
        // Let each town take a turn as a stop; after its turn, every entry is the best trip using only the towns so far as stops.
        for (int k = 0; k < n; k++) {
            for (int i = 0; i < n; i++) {
                if (dist[i][k] == INF) continue;
                for (int j = 0; j < n; j++) {
                    int through = dist[i][k] + dist[k][j];
                    if (through < dist[i][j]) {
                        dist[i][j] = through;
                    }
                }
            }
        }
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (dist[i][j] == INF) dist[i][j] = -1;
            }
        }
        return dist;
    }
}
