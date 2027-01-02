class Solution {
    public int[] countDistinctTypes(int n, int[][] roads, int[] types, int[][] queries) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] r : roads) {
            adj.get(r[0]).add(r[1]);
            adj.get(r[1]).add(r[0]);
        }
        int[] parent = new int[n], depth = new int[n], tin = new int[n], tout = new int[n], it = new int[n];
        boolean[] seen = new boolean[n];
        int[] walk = new int[2 * n];
        int wl = 0;
        int[] stack = new int[n];
        int sp = 0;
        stack[sp++] = 0;
        seen[0] = true;
        walk[wl++] = 0;
        while (sp > 0) {
            int v = stack[sp - 1];
            if (it[v] < adj.get(v).size()) {
                int w = adj.get(v).get(it[v]++);
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    tin[w] = wl;
                    walk[wl++] = w;
                    stack[sp++] = w;
                }
            } else {
                sp--;
                tout[v] = wl;
                walk[wl++] = v;
            }
        }
        int logs = 1;
        while ((1 << logs) <= n) logs++;
        int[][] up = new int[logs][n];
        up[0] = parent;
        for (int k = 1; k < logs; k++)
            for (int v = 0; v < n; v++) up[k][v] = up[k - 1][up[k - 1][v]];
        Map<Integer, Integer> ids = new HashMap<>();
        int[] col = new int[n];
        for (int i = 0; i < n; i++) {
            if (!ids.containsKey(types[i])) ids.put(types[i], ids.size());
            col[i] = ids.get(types[i]);
        }
        int m = queries.length;
        int[] ql = new int[m], qr = new int[m], qe = new int[m];
        for (int j = 0; j < m; j++) {
            int u = queries[j][0], v = queries[j][1];
            if (tin[u] > tin[v]) { int t = u; u = v; v = t; }
            int meet = lca(u, v, depth, up, logs);
            int left = meet == u ? tin[u] : tout[u];
            int right = tin[v];
            int extra = meet == u ? -1 : meet;
            ql[j] = left;
            qr[j] = right;
            qe[j] = extra;
        }
        int root = 1;
        while ((root + 1) * (root + 1) <= m) root++;
        final int block = Math.max(1, (2 * n) / root);
        Integer[] order = new Integer[m];
        for (int j = 0; j < m; j++) order[j] = j;
        Arrays.sort(order, (a, b) -> {
            int ba = ql[a] / block, bb = ql[b] / block;
            if (ba != bb) return Integer.compare(ba, bb);
            return ba % 2 == 0 ? Integer.compare(qr[a], qr[b]) : Integer.compare(qr[b], qr[a]);
        });
        boolean[] inc = new boolean[n];
        int[] cnt = new int[ids.size()];
        int distinct = 0;
        int[] answer = new int[m];
        int cl = 0, cr = -1;
        for (int idx : order) {
            while (cr < qr[idx]) distinct = flip(++cr, walk, col, inc, cnt, distinct);
            while (cl > ql[idx]) distinct = flip(--cl, walk, col, inc, cnt, distinct);
            while (cr > qr[idx]) distinct = flip(cr--, walk, col, inc, cnt, distinct);
            while (cl < ql[idx]) distinct = flip(cl++, walk, col, inc, cnt, distinct);
            int ans = distinct;
            if (qe[idx] >= 0 && cnt[col[qe[idx]]] == 0) ans++;
            answer[idx] = ans;
        }
        return answer;
    }

    static int lca(int a, int b, int[] depth, int[][] up, int logs) {
        if (depth[a] < depth[b]) { int t = a; a = b; b = t; }
        int diff = depth[a] - depth[b];
        for (int k = 0; diff > 0; k++, diff >>= 1)
            if ((diff & 1) == 1) a = up[k][a];
        if (a == b) return a;
        for (int k = logs - 1; k >= 0; k--)
            if (up[k][a] != up[k][b]) { a = up[k][a]; b = up[k][b]; }
        return up[0][a];
    }

    static int flip(int pos, int[] walk, int[] col, boolean[] inc, int[] cnt, int distinct) {
        int x = walk[pos], c = col[x];
        if (inc[x]) {
            inc[x] = false;
            if (--cnt[c] == 0) distinct--;
        } else {
            inc[x] = true;
            if (++cnt[c] == 1) distinct++;
        }
        return distinct;
    }
}
