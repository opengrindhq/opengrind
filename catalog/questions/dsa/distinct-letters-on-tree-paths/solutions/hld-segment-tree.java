class Solution {
    public int distinctLettersOnPaths(int n, String letters, int[][] edges, int[][] ops) {
        long MOD = 1000000007L;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n], depth = new int[n], size = new int[n], heavy = new int[n], head = new int[n], pos = new int[n], order = new int[n], line = new int[n];
        Arrays.fill(parent, -1);
        Arrays.fill(heavy, -1);
        Arrays.fill(size, 1);
        int oc = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int u = stack.pop();
            order[oc++] = u;
            for (int w : adj.get(u)) {
                if (w != parent[u]) {
                    parent[w] = u;
                    depth[w] = depth[u] + 1;
                    stack.push(w);
                }
            }
        }
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            if (parent[u] >= 0) size[parent[u]] += size[u];
        }
        for (int u = 0; u < n; u++) {
            int p = parent[u];
            if (p >= 0 && (heavy[p] == -1 || size[u] > size[heavy[p]])) heavy[p] = u;
        }
        int counter = 0;
        stack.push(0);
        while (!stack.isEmpty()) {
            int top = stack.pop();
            for (int u = top; u != -1; u = heavy[u]) {
                head[u] = top;
                pos[u] = counter;
                line[counter++] = u;
                for (int w : adj.get(u)) {
                    if (w != parent[u] && w != heavy[u]) stack.push(w);
                }
            }
        }
        int[] tree = new int[2 * n];
        for (int u = 0; u < n; u++) tree[n + pos[u]] = 1 << (letters.charAt(u) - 'a');
        for (int i = n - 1; i > 0; i--) tree[i] = tree[2 * i] | tree[2 * i + 1];
        long total = 0, power = 1;
        for (int[] op : ops) {
            if (op[0] == 1) {
                int i = n + pos[op[1]];
                tree[i] = 1 << op[2];
                while (i > 1) {
                    i >>= 1;
                    int left = tree[2 * i], right = tree[2 * i + 1];
                    int both = left | right;
                    tree[i] = both;
                }
            } else {
                int u = op[1], v = op[2], found = 0;
                while (head[u] != head[v]) {
                    if (depth[head[u]] < depth[head[v]]) {
                        int t = u;
                        u = v;
                        v = t;
                    }
                    int top = head[u], up = parent[top];
                    int start = pos[top], end = pos[u];
                    int piece = rangeOr(tree, n, start, end);
                    found |= piece;
                    u = up;
                }
                if (depth[u] > depth[v]) {
                    int t = u;
                    u = v;
                    v = t;
                }
                int start = pos[u], end = pos[v];
                int piece = rangeOr(tree, n, start, end);
                found |= piece;
                long count = Integer.bitCount(found);
                power = power * 3 % MOD;
                total = (total + count * power) % MOD;
            }
        }
        return (int) total;
    }

    private static int rangeOr(int[] tree, int n, int start, int end) {
        int res = 0, l = n + start, r = n + end + 1;
        while (l < r) {
            if ((l & 1) == 1) {
                int node = l++;
                int block = tree[node];
                res |= block;
            }
            if ((r & 1) == 1) {
                int node = --r;
                int block = tree[node];
                res |= block;
            }
            l >>= 1;
            r >>= 1;
        }
        return res;
    }
}
