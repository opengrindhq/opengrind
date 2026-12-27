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
        for (int i : order) {
            int u = edges[i][0], v = edges[i][1], w = edges[i][2];
            int ru = u, rv = v;
            while (parent[ru] != ru) ru = parent[ru];
            while (parent[rv] != rv) rv = parent[rv];
            if (ru != rv) {
                parent[ru] = rv;
                mst += w;
                tree.get(u).add(new int[]{v, w});
                tree.get(v).add(new int[]{u, w});
            } else {
                nonTree.add(new int[]{u, v, w});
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
            for (int[] link : tree.get(x)) {
                int y = link[0], weight = link[1];
                if (!seen[y]) {
                    seen[y] = true;
                    up[y] = x;
                    pw[y] = weight;
                    depth[y] = depth[x] + 1;
                    stack.push(y);
                }
            }
        }
        int best = -1;
        for (int[] e : nonTree) {
            int a = e[0], b = e[1], added = e[2];
            int p = a, q = b, heaviest = -1, lighter = -1;
            while (p != q) {
                if (depth[p] < depth[q]) {
                    int t = p;
                    p = q;
                    q = t;
                }
                int climber = p;
                int passed = pw[climber];
                if (passed > heaviest) {
                    lighter = heaviest;
                    heaviest = passed;
                } else if (passed < heaviest && passed > lighter) {
                    lighter = passed;
                }
                p = up[climber];
            }
            int dropped = heaviest < added ? heaviest : lighter;
            if (dropped >= 0) {
                int price = added - dropped;
                if (best < 0 || price < best) best = price;
            }
        }
        return best < 0 ? -1 : mst + best;
    }
}
