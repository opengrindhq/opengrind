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
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int u = stack.pop();
            tin[u] = count;
            order[count++] = u;
            for (int[] e : adj[u]) {
                int v = e[0];
                if (v != parent[u]) {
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
        for (int c = 0; c < n; c++) {
            add(bit, tin[c], weight[c]);
            add(bit, tout[c] + 1, -weight[c]);
        }
        long total = 0;
        for (int[] q : queries) {
            int kind = q[0], x = q[1], y = q[2], w = q[3];
            if (kind == 1) {
                int child = parent[x] == y ? x : y;
                long change = w - weight[child];
                weight[child] = w;
                add(bit, tin[child], change);
                add(bit, tout[child] + 1, -change);
            } else {
                int meet = lca(x, y, depth, up, LOG);
                long toX = point(bit, tin[x]);
                long toY = point(bit, tin[y]);
                long toMeet = point(bit, tin[meet]);
                long answer = toX + toY - 2 * toMeet;
                total += answer;
            }
        }
        return total;
    }

    private static void add(long[] bit, int i, long delta) {
        for (i++; i < bit.length; i += i & -i) bit[i] += delta;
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
            int digit = diff & 1;
            if (digit == 1) a = up[k][a];
        }
        if (a == b) return a;
        for (int j = LOG - 1; j >= 0; j--) {
            if (up[j][a] != up[j][b]) {
                a = up[j][a];
                b = up[j][b];
            }
        }
        return up[0][a];
    }
}
