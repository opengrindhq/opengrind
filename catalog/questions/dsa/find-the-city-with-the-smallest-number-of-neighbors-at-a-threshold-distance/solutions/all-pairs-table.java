class Solution {
    private static final int INF = 1000000000;

    // The table before any stops: 0 to itself, a road's length both ways, INF for the rest.
    private int[][] roadLengths(int n, int[][] edges) {
        int[][] table = new int[n][n];
        for (int[] row : table) Arrays.fill(row, INF);
        for (int i = 0; i < n; i++) table[i][i] = 0;
        for (int[] e : edges) {
            table[e[0]][e[1]] = e[2];
            table[e[1]][e[0]] = e[2];
        }
        return table;
    }

    public int findTheCity(int n, int[][] edges, int distanceThreshold) {
        int[][] dist = roadLengths(n, edges);
        // Let each city in turn be a stop, and keep any shorter trip it gives.
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++) {
                if (dist[i][k] == INF) continue;
                for (int j = 0; j < n; j++) {
                    int through = dist[i][k] + dist[k][j];
                    if (through < dist[i][j]) dist[i][j] = through;
                }
            }
        int bestCity = -1, bestCount = n;
        for (int i = 0; i < n; i++) {
            List<Integer> close = new ArrayList<>();
            for (int j = 0; j < n; j++)
                if (j != i && dist[i][j] <= distanceThreshold) close.add(j);
            int count = close.size();
            if (count <= bestCount) {
                bestCity = i;
                bestCount = count;
            }
        }
        return bestCity;
    }
}
