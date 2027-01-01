class Solution {
    private int[] up;
    private int[] depth;

    public int[] maxBridgesOnPath(int n, int[][] edges, int[][] queries) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Depth-first walk from node 0. enter: when each node is reached.
        // low: the earliest node its part can get back to.
        int[] enter = new int[n];
        int[] low = new int[n];
        int[] parent = new int[n];
        int[] nextEdge = new int[n];
        Arrays.fill(enter, -1);
        Arrays.fill(parent, -1);
        int[] order = new int[n];
        int reached = 0;
        int[] dfs = new int[n];
        int top = 0;
        enter[0] = 0;
        order[reached++] = 0;
        dfs[top++] = 0;
        while (top > 0) {
            int v = dfs[top - 1];
            if (nextEdge[v] < adj.get(v).size()) {
                int to = adj.get(v).get(nextEdge[v]++);
                if (to == parent[v]) continue;
                if (enter[to] == -1) {
                    parent[to] = v;
                    enter[to] = reached;
                    low[to] = reached;
                    dfs[top++] = to;
                    order[reached++] = to;
                } else {
                    low[v] = Math.min(low[v], enter[to]);
                }
            } else {
                top--;
                if (parent[v] != -1) low[parent[v]] = Math.min(low[parent[v]], low[v]);
            }
        }

        // A node entered by a bridge starts a new group. Any other node joins the group of the node above it.
        // A group is named by its first node. up: the group above it. depth: how many bridges lie between it and the root.
        int[] group = new int[n];
        up = new int[n];
        depth = new int[n];
        for (int i = 1; i < reached; i++) {
            int v = order[i];
            int above = parent[v];
            if (low[v] > enter[above]) {
                group[v] = v;
                up[v] = group[above];
                depth[v] = depth[up[v]] + 1;
            } else {
                group[v] = group[above];
            }
        }

        int[] closedBy = new int[n];
        Arrays.fill(closedBy, -1);
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int A = queries[i][0];
            int B = queries[i][1];
            int C = queries[i][2];
            int D = queries[i][3];
            List<int[]> closed = climb(group[A], group[B]);
            for (int[] bridge : closed) closedBy[bridge[0]] = i;
            List<int[]> route = climb(group[C], group[D]);
            List<int[]> kept = new ArrayList<>();
            for (int[] bridge : route) {
                if (closedBy[bridge[0]] != i) kept.add(bridge);
            }
            answers[i] = kept.size();
        }
        return answers;
    }

    // The bridges between groups x and y, each as its lower and upper group.
    private List<int[]> climb(int x, int y) {
        List<int[]> route = new ArrayList<>();
        while (x != y) {
            if (depth[x] < depth[y]) {
                int t = x;
                x = y;
                y = t;
            }
            route.add(new int[] {x, up[x]});
            x = up[x];
        }
        return route;
    }
}
