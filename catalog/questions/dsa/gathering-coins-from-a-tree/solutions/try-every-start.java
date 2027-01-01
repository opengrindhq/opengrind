import java.util.ArrayList;
import java.util.List;

class Solution {
    public int collectTheCoins(int[] coins, int[][] edges) {
        int n = coins.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int best = 2 * (n - 1);
        for (int start = 0; start < n; start++) {
            // List each vertex with its parent, outward from start, so a vertex comes after its parent.
            List<int[]> order = new ArrayList<>();
            order.add(new int[] {start, -1});
            for (int i = 0; i < order.size(); i++) {
                int v = order.get(i)[0], parent = order.get(i)[1];
                for (int u : adj.get(v)) {
                    if (u != parent) order.add(new int[] {u, v});
                }
            }
            // below[v]: edges from v out to the farthest coin past it, or a negative number when there is none.
            int[] below = new int[n];
            for (int v = 0; v < n; v++) below[v] = coins[v] == 1 ? 0 : -n;
            for (int i = n - 1; i > 0; i--) {
                int v = order.get(i)[0], parent = order.get(i)[1];
                below[parent] = Math.max(below[parent], below[v] + 1);
            }
            // When that coin is two or more edges past v, it can't be collected from v's parent: step onto v.
            List<Integer> walked = new ArrayList<>();
            for (int i = 1; i < n; i++) {
                int v = order.get(i)[0];
                if (below[v] >= 2) walked.add(v);
            }
            int moves = 2 * walked.size();
            best = Math.min(best, moves);
        }
        return best;
    }
}
