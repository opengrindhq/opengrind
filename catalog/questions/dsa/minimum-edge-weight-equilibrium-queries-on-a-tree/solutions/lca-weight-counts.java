class Solution {
    public int[] minOperationsQueries(int n, int[][] edges, int[][] queries) {
        ArrayList<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(new int[]{e[1], e[2]});
            adj[e[1]].add(new int[]{e[0], e[2]});
        }
        int log = 1;
        while ((1 << log) < n) log++;
        int[] depth = new int[n];
        int[] parent = new int[n];
        // cnt[v][w] is how many edges of weight w lie between the root and v.
        int[][] cnt = new int[n][27];
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int v = order[head++];
            for (int[] e : adj[v]) {
                int u = e[0];
                if (seen[u]) continue;
                seen[u] = true;
                parent[u] = v;
                depth[u] = depth[v] + 1;
                cnt[u] = cnt[v].clone();
                cnt[u][e[1]]++;
                order[tail++] = u;
            }
        }
        // up[j][v] is the node 2^j edges above v. A jump past the root stays on the root.
        int[][] up = new int[log][];
        up[0] = parent.clone();
        for (int j = 1; j < log; j++) {
            up[j] = new int[n];
            for (int v = 0; v < n; v++) up[j][v] = up[j - 1][up[j - 1][v]];
        }
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1];
            int top = lca(depth, up, log, a, b);
            int length = depth[a] + depth[b] - 2 * depth[top];
            int best = 0;
            for (int w = 1; w <= 26; w++) {
                // The edges above the top node are in both cnt[a] and cnt[b], so cnt[top] is taken away twice.
                int onPath = cnt[a][w] + cnt[b][w] - 2 * cnt[top][w];
                best = Math.max(best, onPath);
            }
            int changes = length - best;
            answers[i] = changes;
        }
        return answers;
    }

    private static int lca(int[] depth, int[][] up, int log, int x, int y) {
        if (depth[x] < depth[y]) {
            int t = x;
            x = y;
            y = t;
        }
        int gap = depth[x] - depth[y];
        for (int j = 0; gap > 0; j++, gap >>= 1)
            if ((gap & 1) == 1) x = up[j][x];
        if (x == y) return x;
        for (int j = log - 1; j >= 0; j--) {
            int toX = up[j][x], toY = up[j][y];
            if (toX != toY) {
                x = toX;
                y = toY;
            }
        }
        return up[0][x];
    }
}
