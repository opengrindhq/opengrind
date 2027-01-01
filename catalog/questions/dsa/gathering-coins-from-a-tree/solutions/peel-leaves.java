import java.util.ArrayList;
import java.util.List;

class Solution {
    public int collectTheCoins(int[] coins, int[][] edges) {
        int n = coins.length;
        int holders = 0;
        for (int c : coins) holders += c;
        if (holders == 0) return 0;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        int[] deg = new int[n];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        boolean[] removed = new boolean[n];
        int remaining = n;
        // Strip leaves that hold no coin, again and again, until every leaf holds one.
        List<Integer> leaves = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (deg[v] == 1 && coins[v] == 0) leaves.add(v);
        }
        int waiting = leaves.size();
        while (waiting > 0) {
            int v = leaves.remove(leaves.size() - 1);
            removed[v] = true;
            remaining--;
            for (int u : adj.get(v)) {
                if (!removed[u]) {
                    deg[u]--;
                    if (deg[u] == 1 && coins[u] == 0) leaves.add(u);
                }
            }
            waiting = leaves.size();
        }
        // Two more layers of leaves can go: their coins are collected from reach = 1, then 2 edges away.
        List<Integer> layer = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (!removed[v] && deg[v] <= 1) layer.add(v);
        }
        for (int reach = 1; reach <= 2; reach++) {
            List<Integer> next = new ArrayList<>();
            for (int v : layer) {
                removed[v] = true;
                remaining--;
                for (int u : adj.get(v)) {
                    if (!removed[u]) {
                        deg[u]--;
                        if (deg[u] == 1) next.add(u);
                    }
                }
            }
            layer = next;
        }
        int edgesLeft = Math.max(0, remaining - 1);
        return 2 * edgesLeft;
    }
}
