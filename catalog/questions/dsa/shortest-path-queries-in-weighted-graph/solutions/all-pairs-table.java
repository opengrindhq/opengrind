class Solution {
    public int[] shortestDistances(int vertices, int[][] edges, int[][] queries) {
        long INF = (long) 1e18;
        int n = vertices;
        long[][] dist = new long[n + 1][n + 1];
        for (long[] row : dist) Arrays.fill(row, INF);
        for (int i = 1; i <= n; i++) dist[i][i] = 0;
        for (int[] e : edges) {
            if (e[2] < dist[e[0]][e[1]]) {
                dist[e[0]][e[1]] = e[2];
                dist[e[1]][e[0]] = e[2];
            }
        }
        for (int k = 1; k <= n; k++)
            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= n; j++)
                    if (dist[i][k] + dist[k][j] < dist[i][j])
                        dist[i][j] = dist[i][k] + dist[k][j];
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            long d = dist[queries[q][0]][queries[q][1]];
            answers[q] = d < INF ? (int) d : -1;
        }
        return answers;
    }
}
