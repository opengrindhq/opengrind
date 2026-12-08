class Solution {
    public int checkWays(int[][] pairs) {
        boolean[][] adj = new boolean[501][501];
        int[] deg = new int[501];
        boolean[] present = new boolean[501];
        for (int[] p : pairs) {
            int x = p[0], y = p[1];
            adj[x][y] = true;
            adj[y][x] = true;
            deg[x]++;
            deg[y]++;
            present[x] = true;
            present[y] = true;
        }
        // Most pairs first; labels stay ascending among equal counts.
        List<Integer> nodes = new ArrayList<>();
        for (int v = 1; v <= 500; v++) {
            if (present[v]) nodes.add(v);
        }
        nodes.sort((a, b) -> deg[a] != deg[b] ? deg[b] - deg[a] : a - b);
        int n = nodes.size();
        // The root is paired with every other node.
        if (deg[nodes.get(0)] != n - 1) return 0;
        int[] rank = new int[501];
        Arrays.fill(rank, -1);
        for (int i = 0; i < n; i++) rank[nodes.get(i)] = i;
        boolean[][] anc = new boolean[501][501];
        boolean twin = false;
        for (int idx = 1; idx < n; idx++) {
            int v = nodes.get(idx);
            // The nearest earlier partner is the parent.
            int best = -1;
            for (int u = 1; u <= 500; u++) {
                if (adj[v][u] && rank[u] < idx && (best == -1 || rank[u] > rank[best])) best = u;
            }
            if (best == -1) return 0;
            anc[v] = anc[best].clone();
            anc[v][best] = true;
            if (deg[best] == deg[v]) twin = true;
        }
        for (int[] p : pairs) {
            int x = p[0], y = p[1];
            if (!anc[y][x] && !anc[x][y]) return 0;
        }
        long total = 0;
        for (int v : nodes) {
            for (int u = 1; u <= 500; u++) {
                if (anc[v][u]) total++;
            }
        }
        if (total != pairs.length) return 0;
        return twin ? 2 : 1;
    }
}
