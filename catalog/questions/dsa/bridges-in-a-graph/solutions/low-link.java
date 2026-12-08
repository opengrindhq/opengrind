import java.util.*;

class Solution {
    private List<List<int[]>> adj;
    private int[] tin, low;
    private int timer;
    private List<int[]> found;

    public int[][] findBridges(int n, int[][] edges) {
        adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i++) {
            adj.get(edges[i][0]).add(new int[] {edges[i][1], i});
            adj.get(edges[i][1]).add(new int[] {edges[i][0], i});
        }
        tin = new int[n];
        low = new int[n];
        Arrays.fill(tin, -1);
        timer = 0;
        found = new ArrayList<>();
        visit(0, -1);
        found.sort((x, y) -> x[0] != y[0] ? Integer.compare(x[0], y[0]) : Integer.compare(x[1], y[1]));
        return found.toArray(new int[0][]);
    }

    private void visit(int v, int parentEdge) {
        tin[v] = low[v] = timer++;
        for (int[] step : adj.get(v)) {
            int to = step[0], idx = step[1];
            if (idx == parentEdge) continue;
            if (tin[to] != -1) {
                low[v] = Math.min(low[v], tin[to]);
            } else {
                visit(to, idx);
                low[v] = Math.min(low[v], low[to]);
                if (low[to] > tin[v]) {
                    found.add(new int[] {Math.min(v, to), Math.max(v, to)});
                }
            }
        }
    }
}
