class Solution {
    static final class Seg {
        final boolean empty;
        final boolean ok;
        final int first;
        final int last;
        final int fdir;
        final int ldir;

        Seg(boolean empty, boolean ok, int first, int last, int fdir, int ldir) {
            this.empty = empty;
            this.ok = ok;
            this.first = first;
            this.last = last;
            this.fdir = fdir;
            this.ldir = ldir;
        }
    }

    static final Seg EMPTY = new Seg(true, false, 0, 0, 0, 0);

    static Seg merge(Seg a, Seg b) {
        if (a.empty) return b;
        if (b.empty) return a;
        if (!a.ok || !b.ok) return new Seg(false, false, a.first, b.last, 0, 0);
        int d = Integer.signum(b.first - a.last);
        boolean ok = d != 0 && d != a.ldir && d != b.fdir;
        return new Seg(false, ok, a.first, b.last, a.fdir != 0 ? a.fdir : d, b.ldir != 0 ? b.ldir : d);
    }

    static Seg flip(Seg a) {
        if (a.empty) return a;
        return new Seg(false, a.ok, a.last, a.first, -a.ldir, -a.fdir);
    }

    static void build(Seg[] t, int[] vals, int node, int lo, int hi) {
        if (lo == hi) {
            t[node] = new Seg(false, true, vals[lo], vals[lo], 0, 0);
            return;
        }
        int mid = (lo + hi) / 2;
        build(t, vals, 2 * node, lo, mid);
        build(t, vals, 2 * node + 1, mid + 1, hi);
        t[node] = merge(t[2 * node], t[2 * node + 1]);
    }

    static void setValue(Seg[] t, int node, int lo, int hi, int i, int x) {
        if (lo == hi) {
            t[node] = new Seg(false, true, x, x, 0, 0);
            return;
        }
        int mid = (lo + hi) / 2;
        if (i <= mid) setValue(t, 2 * node, lo, mid, i, x);
        else setValue(t, 2 * node + 1, mid + 1, hi, i, x);
        t[node] = merge(t[2 * node], t[2 * node + 1]);
    }

    static Seg query(Seg[] t, int node, int lo, int hi, int l, int r) {
        if (r < lo || hi < l) return EMPTY;
        if (l <= lo && hi <= r) return t[node];
        int mid = (lo + hi) / 2;
        return merge(query(t, 2 * node, lo, mid, l, r), query(t, 2 * node + 1, mid + 1, hi, l, r));
    }

    public boolean[] alternatingPathQueries(int[] heights, int[] edges, int[] queries) {
        int n = heights.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i += 2) {
            adj.get(edges[i]).add(edges[i + 1]);
            adj.get(edges[i + 1]).add(edges[i]);
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] depth = new int[n];
        int[] order = new int[n];
        int oc = 0;
        boolean[] seen = new boolean[n];
        seen[0] = true;
        int[] todo = new int[n];
        int tc = 0;
        todo[tc++] = 0;
        while (tc > 0) {
            int v = todo[--tc];
            order[oc++] = v;
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    todo[tc++] = w;
                }
            }
        }
        int[] sz = new int[n];
        Arrays.fill(sz, 1);
        int[] heavy = new int[n];
        Arrays.fill(heavy, -1);
        for (int k = n - 1; k >= 0; k--) {
            int v = order[k], p = parent[v];
            if (p >= 0) {
                sz[p] += sz[v];
                if (heavy[p] == -1 || sz[v] > sz[heavy[p]]) heavy[p] = v;
            }
        }
        int[] head = new int[n], pos = new int[n];
        int cur = 0;
        int[] work = new int[n];
        int wc = 0;
        work[wc++] = 0;
        while (wc > 0) {
            int top = work[--wc];
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = cur++;
                for (int w : adj.get(u)) if (w != parent[u] && w != heavy[u]) work[wc++] = w;
            }
        }
        int[] vals = new int[n];
        for (int v = 0; v < n; v++) vals[pos[v]] = heights[v];
        Seg[] tree = new Seg[4 * n];
        build(tree, vals, 1, 0, n - 1);
        boolean[] answers = new boolean[queries.length / 3];
        int ac = 0;
        for (int i = 0; i < queries.length; i += 3) {
            int kind = queries[i], x = queries[i + 1], y = queries[i + 2];
            if (kind == 1) {
                setValue(tree, 1, 0, n - 1, pos[x], y);
                continue;
            }
            Seg left = EMPTY, right = EMPTY;
            int a = x, b = y;
            while (head[a] != head[b]) {
                if (depth[head[a]] >= depth[head[b]]) {
                    left = merge(left, flip(query(tree, 1, 0, n - 1, pos[head[a]], pos[a])));
                    a = parent[head[a]];
                } else {
                    right = merge(query(tree, 1, 0, n - 1, pos[head[b]], pos[b]), right);
                    b = parent[head[b]];
                }
            }
            Seg middle = pos[a] >= pos[b] ? flip(query(tree, 1, 0, n - 1, pos[b], pos[a])) : query(tree, 1, 0, n - 1, pos[a], pos[b]);
            Seg total = merge(merge(left, middle), right);
            answers[ac++] = total.empty || total.ok;
        }
        return Arrays.copyOf(answers, ac);
    }
}
