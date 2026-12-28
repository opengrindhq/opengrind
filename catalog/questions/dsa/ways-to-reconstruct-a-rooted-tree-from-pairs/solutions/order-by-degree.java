class Solution {
    public int checkWays(int[][] pairs) {
        boolean[][] adj = new boolean[501][501];
        int[] deg = new int[501];
        boolean[] present = new boolean[501];
        for (int[] pair : pairs) {
            int x = pair[0], y = pair[1];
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
        int[] counts = new int[n];
        for (int i = 0; i < n; i++) counts[i] = deg[nodes.get(i)];
        // The root is paired with every other node.
        if (counts[0] != n - 1) return 0;
        int[] rank = new int[501];
        Arrays.fill(rank, -1);
        for (int i = 0; i < n; i++) rank[nodes.get(i)] = i;
        // The tree is a list of [node, parent], and anc holds every node above each node.
        List<int[]> tree = new ArrayList<>();
        tree.add(new int[] {nodes.get(0), -1});
        boolean[][] anc = new boolean[501][501];
        boolean twin = false;
        for (int idx = 1; idx < n; idx++) {
            int v = nodes.get(idx);
            // The nearest earlier partner is the deepest ancestor, which is the parent.
            int p = -1;
            for (int u = 1; u <= 500; u++) {
                if (adj[v][u] && rank[u] < idx && (p == -1 || rank[u] > rank[p])) p = u;
            }
            if (p == -1) return 0;
            tree.add(new int[] {v, p});
            boolean[] above = anc[p].clone();
            above[p] = true;
            anc[v] = above;
            int parentPairs = counts[rank[p]], ownPairs = counts[idx];
            // A parent with as many pairs as its child has only that child, so the two can swap places.
            if (parentPairs == ownPairs) twin = true;
        }
        // Every pair must be an ancestor link, and the tree must have no other links.
        for (int[] pair : pairs) {
            int x = pair[0], y = pair[1];
            if (!anc[y][x] && !anc[x][y]) return 0;
        }
        long links = 0;
        for (int v : nodes) {
            for (int u = 1; u <= 500; u++) {
                if (anc[v][u]) links++;
            }
        }
        if (links != pairs.length) return 0;
        return twin ? 2 : 1;
    }
}
