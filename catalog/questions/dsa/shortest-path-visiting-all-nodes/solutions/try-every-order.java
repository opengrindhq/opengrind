import java.util.*;

class Solution {
    private int n;
    private int[][] dist;
    private int[] order;
    private boolean[] used;
    private int best;

    public int shortestPathLength(int[][] graph) {
        n = graph.length;
        int inf = 1000;  // more than any real distance, and safe to add to itself
        // Shortest distance between every pair of nodes, found by Floyd-Warshall.
        dist = new int[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(dist[i], inf);
            dist[i][i] = 0;
            for (int j : graph[i]) dist[i][j] = 1;
        }
        for (int k = 0; k < n; k++)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dist[i][j] = Math.min(dist[i][j], dist[i][k] + dist[k][j]);
        // Try every order of first visits; the walk between consecutive nodes follows shortest paths.
        order = new int[n];
        used = new boolean[n];
        best = Integer.MAX_VALUE;
        place(0, 0);
        return best;
    }

    // Fill place `at` of the order with each node not yet used. `total` is the length of the legs so far.
    private void place(int at, int total) {
        if (at == n) {
            best = Math.min(best, total);
            return;
        }
        for (int node = 0; node < n; node++) {
            if (used[node]) continue;
            used[node] = true;
            order[at] = node;
            place(at + 1, at == 0 ? 0 : total + dist[order[at - 1]][node]);
            used[node] = false;
        }
    }
}
