import java.util.*;

class Solution {
    public boolean[] distanceLimitedPathsExist(int n, int[][] edgeList, int[][] queries) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }
        int[][] edges = edgeList.clone();
        Arrays.sort(edges, (a, b) -> Integer.compare(a[2], b[2]));
        // Query numbers, smallest limit first. The numbers say where each answer belongs.
        Integer[] order = new Integer[queries.length];
        for (int i = 0; i < queries.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (x, y) -> Integer.compare(queries[x][2], queries[y][2]));
        boolean[] answer = new boolean[queries.length];
        int k = 0;
        for (int qi : order) {
            int p = queries[qi][0], q = queries[qi][1], limit = queries[qi][2];
            // Edges joined for smaller limits stay joined, so k never moves back.
            while (k < edges.length && edges[k][2] < limit) {
                int u = edges[k][0], v = edges[k][1];
                int rootU = root(parent, u), rootV = root(parent, v);
                parent[rootU] = rootV;
                k++;
            }
            int rootP = root(parent, p), rootQ = root(parent, q);
            answer[qi] = rootP == rootQ;
        }
        return answer;
    }

    private int root(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
