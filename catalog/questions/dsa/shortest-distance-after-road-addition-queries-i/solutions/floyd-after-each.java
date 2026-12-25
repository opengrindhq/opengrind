class Solution {
    public int[] shortestDistanceAfterQueries(int n, int[][] queries) {
        // After each query, recompute the distance between every pair of cities from scratch.
        final int unreachable = n + 1;
        boolean[][] roads = new boolean[n][n];
        for (int i = 0; i + 1 < n; i++) {
            roads[i][i + 1] = true;
        }
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int u = queries[q][0], v = queries[q][1];
            roads[u][v] = true;
            int[][] dist = new int[n][n];
            for (int a = 0; a < n; a++) {
                for (int b = 0; b < n; b++) {
                    dist[a][b] = a == b ? 0 : (roads[a][b] ? 1 : unreachable);
                }
            }
            for (int middle = 0; middle < n; middle++) {
                for (int a = 0; a < n; a++) {
                    for (int b = 0; b < n; b++) {
                        if (dist[a][middle] + dist[middle][b] < dist[a][b]) {
                            dist[a][b] = dist[a][middle] + dist[middle][b];
                        }
                    }
                }
            }
            answer[q] = dist[0][n - 1];
        }
        return answer;
    }
}
