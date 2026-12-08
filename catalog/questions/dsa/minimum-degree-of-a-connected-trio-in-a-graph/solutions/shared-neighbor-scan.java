class Solution {
    public int minTrioDegree(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        boolean[][] linked = new boolean[n + 1][n + 1];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
            linked[e[0]][e[1]] = true;
            linked[e[1]][e[0]] = true;
        }
        int[] deg = new int[n + 1];
        for (int i = 0; i <= n; i++) deg[i] = adj.get(i).size();
        for (List<Integer> list : adj) list.sort((a, b) -> deg[a] - deg[b]);
        int best = -1;
        for (int[] e : edges) {
            int u = e[0], v = e[1];
            for (int w : adj.get(u)) {
                if (linked[v][w]) {
                    int d = deg[u] + deg[v] + deg[w] - 6;
                    if (best == -1 || d < best) best = d;
                    break;
                }
            }
        }
        return best;
    }
}
