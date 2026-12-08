class Solution {
    private List<Integer>[] adj;
    private int[] disc;
    private int[] low;
    private int timer;
    private int blocks;

    private void dfs(int u, int parent) {
        disc[u] = low[u] = ++timer;
        for (int v : adj[u]) {
            if (v == parent) continue;
            if (disc[v] == 0) {
                dfs(v, u);
                low[u] = Math.min(low[u], low[v]);
                if (low[v] >= disc[u]) blocks++;
            } else {
                low[u] = Math.min(low[u], disc[v]);
            }
        }
    }

    public int countBiconnected(int n, int[][] edges) {
        adj = new ArrayList[n + 1];
        for (int i = 0; i <= n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(e[1]);
            adj[e[1]].add(e[0]);
        }
        disc = new int[n + 1];
        low = new int[n + 1];
        timer = 0;
        blocks = 0;
        for (int s = 1; s <= n; s++) {
            if (disc[s] == 0 && !adj[s].isEmpty()) dfs(s, 0);
        }
        return blocks;
    }
}
