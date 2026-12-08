class Solution {
    public int secondBestMst(int n, int[][] edges) {
        Integer[] order = new Integer[edges.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> edges[a][2] - edges[b][2]);
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int mst = 0;
        List<List<int[]>> tree = new ArrayList<>();
        for (int i = 0; i < n; i++) tree.add(new ArrayList<>());
        List<int[]> nonTree = new ArrayList<>();
        for (int idx : order) {
            int[] e = edges[idx];
            int ru = e[0];
            while (parent[ru] != ru) ru = parent[ru];
            int rv = e[1];
            while (parent[rv] != rv) rv = parent[rv];
            if (ru != rv) {
                parent[ru] = rv;
                mst += e[2];
                tree.get(e[0]).add(new int[]{e[1], e[2]});
                tree.get(e[1]).add(new int[]{e[0], e[2]});
            } else {
                nonTree.add(e);
            }
        }
        int[] up = new int[n], pw = new int[n], depth = new int[n];
        boolean[] seen = new boolean[n];
        seen[0] = true;
        up[0] = -1;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int x = stack.pop();
            for (int[] p : tree.get(x)) {
                int y = p[0];
                if (!seen[y]) {
                    seen[y] = true;
                    up[y] = x;
                    pw[y] = p[1];
                    depth[y] = depth[x] + 1;
                    stack.push(y);
                }
            }
        }
        int best = -1;
        for (int[] f : nonTree) {
            int u = f[0], v = f[1], top1 = -1, top2 = -1;
            while (u != v) {
                if (depth[u] < depth[v]) {
                    int t = u;
                    u = v;
                    v = t;
                }
                int x = pw[u];
                if (x > top1) { top2 = top1; top1 = x; }
                else if (x < top1 && x > top2) top2 = x;
                u = up[u];
            }
            int drop = top1 < f[2] ? top1 : top2;
            if (drop >= 0 && (best < 0 || f[2] - drop < best)) best = f[2] - drop;
        }
        return best < 0 ? -1 : mst + best;
    }
}
