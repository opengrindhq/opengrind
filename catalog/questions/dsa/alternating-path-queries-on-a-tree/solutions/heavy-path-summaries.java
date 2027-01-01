class Solution {
    // What a stretch keeps. A step is 1 for up, -1 for down and 0 for none. null is the empty stretch.
    record Summary(boolean ok, int firstHeight, int lastHeight, int firstStep, int lastStep) {}

    private int leaves;
    private int[] parent, depth, head, pos;
    private Summary[] tree;

    private static Summary merge(Summary p, Summary q) {
        if (p == null) return q;
        if (q == null) return p;
        // The only new step is from p's last height to q's first.
        int step = Integer.compare(q.firstHeight, p.lastHeight);
        boolean ok = p.ok && q.ok && step != 0 && step != p.lastStep && step != q.firstStep;
        return new Summary(ok, p.firstHeight, q.lastHeight,
                p.firstStep != 0 ? p.firstStep : step, q.lastStep != 0 ? q.lastStep : step);
    }

    // The same stretch read from its other end.
    private static Summary flip(Summary p) {
        return new Summary(p.ok, p.lastHeight, p.firstHeight, -p.lastStep, -p.firstStep);
    }

    // Join the few nodes that exactly cover positions low to high, in order.
    private Summary read(int low, int high) {
        Summary front = null, back = null;
        for (int i = low + leaves, j = high + leaves + 1; i < j; i /= 2, j /= 2) {
            if (i % 2 == 1) front = merge(front, tree[i++]);
            if (j % 2 == 1) back = merge(tree[--j], back);
        }
        return merge(front, back);
    }

    private boolean pathOk(int a, int b) {
        Summary left = null, right = null;
        while (head[a] != head[b]) {
            // Take the chain whose head is deeper, up to its head, then step to the head's parent.
            if (depth[head[a]] >= depth[head[b]]) {
                int low = pos[head[a]], high = pos[a];
                left = merge(left, flip(read(low, high)));
                a = parent[head[a]];
            } else {
                int low = pos[head[b]], high = pos[b];
                right = merge(read(low, high), right);
                b = parent[head[b]];
            }
        }
        int low = Math.min(pos[a], pos[b]), high = Math.max(pos[a], pos[b]);
        Summary middle = read(low, high);
        if (pos[a] > pos[b]) middle = flip(middle);
        Summary total = merge(merge(left, middle), right);
        return total.ok;
    }

    public boolean[] alternatingPathQueries(int[] heights, int[] edges, int[] queries) {
        int n = heights.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i += 2) {
            adj.get(edges[i]).add(edges[i + 1]);
            adj.get(edges[i + 1]).add(edges[i]);
        }

        // Root the tree at city 0. order lists every parent before its children.
        parent = new int[n];
        Arrays.fill(parent, -1);
        depth = new int[n];
        int[] order = new int[n];
        int found = 1;
        for (int k = 0; k < found; k++) {
            int v = order[k];
            for (int w : adj.get(v)) {
                if (w != parent[v]) {
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    order[found++] = w;
                }
            }
        }

        // size: cities in this part of the tree. heavy: the child with the largest part.
        int[] size = new int[n], heavy = new int[n];
        Arrays.fill(size, 1);
        Arrays.fill(heavy, -1);
        for (int k = n - 1; k > 0; k--) {
            int v = order[k], p = parent[v];
            size[p] += size[v];
            if (heavy[p] == -1 || size[v] > size[heavy[p]]) heavy[p] = v;
        }

        // A chain starts at the root and at every child that isn't the heavy one.
        // Lay the chains out one after the other on a line, so part of a chain is a range of positions.
        head = new int[n];
        pos = new int[n];
        int[] line = new int[n];
        int placed = 0;
        for (int top : order) {
            if (top != 0 && heavy[parent[top]] == top) continue;
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = placed;
                line[placed++] = u;
            }
        }

        // A segment tree over the line: the children of a node are 2 * node and 2 * node + 1, the leaves start at leaves.
        leaves = 1;
        while (leaves < n) leaves *= 2;
        tree = new Summary[2 * leaves];
        for (int i = 0; i < n; i++) tree[leaves + i] = new Summary(true, heights[line[i]], heights[line[i]], 0, 0);
        for (int node = leaves - 1; node > 0; node--) tree[node] = merge(tree[2 * node], tree[2 * node + 1]);

        boolean[] answers = new boolean[queries.length / 3];
        int count = 0;
        for (int q = 0; q < queries.length; q += 3) {
            int kind = queries[q], x = queries[q + 1], y = queries[q + 2];
            if (kind == 2) {
                answers[count++] = pathOk(x, y);
                continue;
            }
            int node = pos[x] + leaves;
            tree[node] = new Summary(true, y, y, 0, 0);
            while (node > 1) {
                node /= 2;
                tree[node] = merge(tree[2 * node], tree[2 * node + 1]);
            }
        }
        return Arrays.copyOf(answers, count);
    }
}
