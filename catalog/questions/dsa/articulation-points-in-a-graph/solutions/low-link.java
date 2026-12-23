import java.util.*;

class Solution {
    private List<List<int[]>> adj;
    private int[] tin, low;
    private boolean[] isCut;
    private int timer;

    public int[] findArticulationPoints(int n, int[][] edges) {
        adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i++) {
            adj.get(edges[i][0]).add(new int[] {edges[i][1], i});
            adj.get(edges[i][1]).add(new int[] {edges[i][0], i});
        }
        tin = new int[n];
        low = new int[n];
        Arrays.fill(tin, -1);
        Arrays.fill(low, -1);
        isCut = new boolean[n];
        timer = 0;
        for (int v = 0; v < n; v++) {
            if (tin[v] == -1) visit(v, -1, true);
        }
        List<Integer> result = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (isCut[v]) result.add(v);
        }
        if (result.isEmpty()) return new int[] {-1};
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }

    private void visit(int v, int parentEdge, boolean isRoot) {
        int reach = timer++; // the smallest number this part can get back to
        tin[v] = low[v] = reach;
        int children = 0;
        for (int[] step : adj.get(v)) {
            int to = step[0], idx = step[1];
            if (idx == parentEdge) continue;
            if (tin[to] != -1) {
                low[v] = reach = Math.min(reach, tin[to]);
            } else {
                children++;
                visit(to, idx, false);
                if (!isRoot && low[to] >= tin[v]) isCut[v] = true;
                low[v] = reach = Math.min(reach, low[to]);
            }
        }
        if (isRoot) isCut[v] = children >= 2;
    }
}
