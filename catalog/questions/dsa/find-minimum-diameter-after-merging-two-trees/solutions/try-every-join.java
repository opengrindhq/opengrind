import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int minimumDiameterAfterMerge(int[][] edges1, int[][] edges2) {
        int n = edges1.length + 1;
        int m = edges2.length + 1;
        int best = n + m; // longer than any path in the joined tree
        for (int u = 0; u < n; u++) {
            for (int v = 0; v < m; v++) {
                int[][] merged = Arrays.copyOf(edges1, n + m - 1);
                for (int i = 0; i < m - 1; i++) {
                    merged[n - 1 + i] = new int[] {edges2[i][0] + n, edges2[i][1] + n};
                }
                merged[n + m - 2] = new int[] {u, n + v};
                int d = diameter(merged);
                best = Math.min(best, d);
            }
        }
        return best;
    }

    private List<List<Integer>> neighbours(int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= edges.length; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        return adj;
    }

    // A farthest node from src, and its distance.
    private int[] farthest(List<List<Integer>> adj, int src) {
        int n = adj.size();
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[src] = 0;
        int[] order = new int[n];
        int count = 0;
        order[count++] = src;
        for (int i = 0; i < count; i++) {
            int u = order[i];
            for (int v : adj.get(u)) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    order[count++] = v;
                }
            }
        }
        int far = order[count - 1]; // nodes join nearest first, so the last one is a farthest
        return new int[] {far, dist[far]};
    }

    private int diameter(int[][] edges) {
        List<List<Integer>> adj = neighbours(edges);
        int end = farthest(adj, 0)[0];
        return farthest(adj, end)[1];
    }
}
