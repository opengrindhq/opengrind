import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int minimumDiameterAfterMerge(int[][] edges1, int[][] edges2) {
        int d1 = diameter(edges1);
        int d2 = diameter(edges2);
        // A centre of a tree is half its diameter, rounded up, from its farthest node.
        int reach1 = (d1 + 1) / 2;
        int reach2 = (d2 + 1) / 2;
        int across = reach1 + 1 + reach2;
        return Math.max(Math.max(d1, d2), across);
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
        int away = dist[far];
        return new int[] {far, away};
    }

    private int diameter(int[][] edges) {
        List<List<Integer>> adj = neighbours(edges);
        int end = farthest(adj, 0)[0];
        return farthest(adj, end)[1];
    }
}
