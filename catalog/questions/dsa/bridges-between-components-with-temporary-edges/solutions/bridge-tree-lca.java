class Solution {
    public int[] maxBridgesOnPath(int n, int[][] edges, int[][] queries) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] tin = new int[n];
        int[] low = new int[n];
        int[] parent = new int[n];
        int[] nextEdge = new int[n];
        Arrays.fill(tin, -1);
        Arrays.fill(parent, -1);
        boolean[] isBridge = new boolean[n];
        int[] order = new int[n];
        int orderSize = 0;
        tin[0] = 0;
        low[0] = 0;
        int timer = 1;
        int[] dfs = new int[n];
        int top = 0;
        dfs[top++] = 0;
        order[orderSize++] = 0;
        while (top > 0) {
            int v = dfs[top - 1];
            if (nextEdge[v] < adj.get(v).size()) {
                int to = adj.get(v).get(nextEdge[v]++);
                if (to == parent[v]) continue;
                if (tin[to] == -1) {
                    parent[to] = v;
                    tin[to] = timer;
                    low[to] = timer;
                    timer++;
                    dfs[top++] = to;
                    order[orderSize++] = to;
                } else {
                    low[v] = Math.min(low[v], tin[to]);
                }
            } else {
                top--;
                if (parent[v] != -1) low[parent[v]] = Math.min(low[parent[v]], low[v]);
            }
        }
        for (int i = 0; i < orderSize; i++) {
            int v = order[i];
            if (parent[v] != -1) isBridge[v] = low[v] > tin[parent[v]];
        }
        int[] comp = new int[n];
        int groups = 0;
        for (int i = 0; i < orderSize; i++) {
            int v = order[i];
            if (parent[v] == -1 || isBridge[v]) comp[v] = groups++;
            else comp[v] = comp[parent[v]];
        }
        List<List<Integer>> tree = new ArrayList<>();
        for (int i = 0; i < groups; i++) tree.add(new ArrayList<>());
        for (int i = 0; i < orderSize; i++) {
            int v = order[i];
            if (isBridge[v]) {
                int a = comp[parent[v]];
                int b = comp[v];
                tree.get(a).add(b);
                tree.get(b).add(a);
            }
        }
        int[] depth = new int[groups];
        int[] up0 = new int[groups];
        boolean[] seen = new boolean[groups];
        int[] bfs = new int[groups];
        int head = 0;
        int tail = 0;
        bfs[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int x = bfs[head++];
            for (int y : tree.get(x)) {
                if (!seen[y]) {
                    seen[y] = true;
                    depth[y] = depth[x] + 1;
                    up0[y] = x;
                    bfs[tail++] = y;
                }
            }
        }
        int levels = 1;
        while ((1 << levels) <= groups) levels++;
        int[][] up = new int[levels][];
        up[0] = up0;
        for (int k = 1; k < levels; k++) {
            up[k] = new int[groups];
            for (int x = 0; x < groups; x++) up[k][x] = up[k - 1][up[k - 1][x]];
        }
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int[] q = queries[i];
            int a = comp[q[0]];
            int b = comp[q[1]];
            int c = comp[q[2]];
            int d = comp[q[3]];
            int ab = dist(depth, up, levels, a, b);
            int cd = dist(depth, up, levels, c, d);
            int ac = dist(depth, up, levels, a, c);
            int bd = dist(depth, up, levels, b, d);
            int ad = dist(depth, up, levels, a, d);
            int bc = dist(depth, up, levels, b, c);
            // Bridges on the path from C to D that also lie on the path from A to B stop being bridges.
            // Pair the four ends the other way: each shared bridge is in ab + cd twice, and in the shorter pairing not at all.
            int both = ab + cd;
            int straight = ac + bd;
            int crossed = ad + bc;
            int shorter = Math.min(straight, crossed);
            int saved = both - shorter;
            int overlap = Math.max(0, saved) / 2;
            answers[i] = cd - overlap;
        }
        return answers;
    }

    private static int dist(int[] depth, int[][] up, int levels, int a, int b) {
        return depth[a] + depth[b] - 2 * depth[lca(depth, up, levels, a, b)];
    }

    private static int lca(int[] depth, int[][] up, int levels, int a, int b) {
        if (depth[a] < depth[b]) {
            int t = a;
            a = b;
            b = t;
        }
        int diff = depth[a] - depth[b];
        for (int k = 0; diff > 0; k++, diff >>= 1) {
            if ((diff & 1) == 1) a = up[k][a];
        }
        if (a == b) return a;
        for (int k = levels - 1; k >= 0; k--) {
            if (up[k][a] != up[k][b]) {
                a = up[k][a];
                b = up[k][b];
            }
        }
        return up[0][a];
    }
}
