class Solution {
    public long totalTravel(int n, int[][] edges, int[] battles) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        int[] depth = new int[n];
        boolean[] seen = new boolean[n];
        int[] queue = new int[n];
        int head = 0, tail = 0;
        queue[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int x = queue[head++];
            for (int y : adj.get(x)) {
                if (!seen[y]) {
                    seen[y] = true;
                    parent[y] = x;
                    depth[y] = depth[x] + 1;
                    queue[tail++] = y;
                }
            }
        }
        int levels = 1;
        while ((1 << levels) < n) levels++;
        int[][] up = new int[levels][n];
        up[0] = parent;
        for (int k = 1; k < levels; k++)
            for (int v = 0; v < n; v++) up[k][v] = up[k - 1][up[k - 1][v]];
        long total = 0;
        int cur = 0;
        for (int b : battles) {
            int a = cur, d = b;
            if (depth[a] < depth[d]) {
                int t = a;
                a = d;
                d = t;
            }
            int diff = depth[a] - depth[d];
            for (int k = 0; diff > 0; k++, diff >>= 1)
                if ((diff & 1) == 1) a = up[k][a];
            if (a != d) {
                for (int k = levels - 1; k >= 0; k--)
                    if (up[k][a] != up[k][d]) {
                        a = up[k][a];
                        d = up[k][d];
                    }
                a = up[0][a];
            }
            total += depth[cur] + depth[b] - 2 * depth[a];
            cur = b;
        }
        return total;
    }
}
