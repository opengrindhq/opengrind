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
            for (int w = 1; w <= 26; w++)
                best = Math.max(best, cnt[a][w] + cnt[b][w] - 2 * cnt[top][w]);
            answers[i] = length - best;
        }
        return answers;
    }

    private static int lca(int[] depth, int[][] up, int log, int a, int b) {
        if (depth[a] < depth[b]) {
            int t = a;
            a = b;
            b = t;
        }
        int diff = depth[a] - depth[b];
        for (int j = 0; diff > 0; j++, diff >>= 1)
            if ((diff & 1) == 1) a = up[j][a];
        if (a == b) return a;
        for (int j = log - 1; j >= 0; j--)
            if (up[j][a] != up[j][b]) {
                a = up[j][a];
                b = up[j][b];
            }
        return up[0][a];
    }
}
