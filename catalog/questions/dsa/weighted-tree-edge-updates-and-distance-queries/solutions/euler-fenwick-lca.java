class Solution {
    public long weightedTreeQuerySum(int n, int[][] edges, int[][] queries) {
        List<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) {
            adj[e[0]].add(new int[]{e[1], e[2]});
            adj[e[1]].add(new int[]{e[0], e[2]});
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] weight = new int[n];
        int[] depth = new int[n];
        int[] tin = new int[n];
        int[] size = new int[n];
        Arrays.fill(size, 1);
        int[] order = new int[n];
        int count = 0;
        boolean[] seen = new boolean[n];
        seen[0] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int u = stack.pop();
            tin[u] = count;
            order[count++] = u;
            for (int[] e : adj[u]) {
                int v = e[0];
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    weight[v] = e[1];
                    depth[v] = depth[u] + 1;
                    stack.push(v);
                }
            }
        }
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            if (parent[u] >= 0) size[parent[u]] += size[u];
        }
        int[] tout = new int[n];
        for (int u = 0; u < n; u++) tout[u] = tin[u] + size[u] - 1;
        int LOG = Math.max(1, 32 - Integer.numberOfLeadingZeros(n));
        int[][] up = new int[LOG][n];
        for (int v = 0; v < n; v++) up[0][v] = parent[v] < 0 ? 0 : parent[v];
        for (int k = 1; k < LOG; k++)
            for (int v = 0; v < n; v++) up[k][v] = up[k - 1][up[k - 1][v]];
        long[] bit = new long[n + 1];
        for (int c = 0; c < n; c++) rangeAdd(bit, tin[c], tout[c], weight[c]);
        long total = 0;
        for (int[] q : queries) {
            if (q[0] == 1) {
                int x = q[1], y = q[2];
                int c = parent[x] == y ? x : y;
                rangeAdd(bit, tin[c], tout[c], q[3] - weight[c]);
                weight[c] = q[3];
            } else {
                int top = lca(q[1], q[2], depth, up, LOG);
                total += point(bit, tin[q[1]]) + point(bit, tin[q[2]]) - 2 * point(bit, tin[top]);
            }
        }
        return total;
    }

    private static void add(long[] bit, int i, long delta) {
        for (i++; i < bit.length; i += i & -i) bit[i] += delta;
    }

    private static void rangeAdd(long[] bit, int l, int r, long delta) {
        add(bit, l, delta);
        add(bit, r + 1, -delta);
    }

    private static long point(long[] bit, int i) {
        long s = 0;
        for (i++; i > 0; i -= i & -i) s += bit[i];
        return s;
    }

    private static int lca(int a, int b, int[] depth, int[][] up, int LOG) {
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
        for (int k = LOG - 1; k >= 0; k--) {
            if (up[k][a] != up[k][b]) {
                a = up[k][a];
                b = up[k][b];
            }
        }
        return up[0][a];
    }
}
