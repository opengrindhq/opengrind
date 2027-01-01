class Solution {
    private int[] parent;
    private int[] enter;
    private int[] low;

    public int[] maxBridgesOnPath(int n, int[][] edges, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int A = queries[i][0];
            int B = queries[i][1];
            int C = queries[i][2];
            int D = queries[i][3];
            int[][] changed = Arrays.copyOf(edges, edges.length + 1);
            changed[edges.length] = new int[] {A, B};
            walk(n, changed, C);
            // Follow the walk back from D to C. Any path from C to D crosses the same bridges.
            List<Integer> path = new ArrayList<>();
            path.add(D);
            List<int[]> kept = new ArrayList<>();
            int v = D;
            while (v != C) {
                int above = parent[v];
                if (low[v] > enter[above]) kept.add(new int[] {above, v});
                path.add(above);
                v = above;
            }
            answers[i] = kept.size();
        }
        return answers;
    }

    // Depth-first walk. enter: when each node is reached. low: the earliest node its part can get back to.
    private void walk(int n, int[][] changed, int start) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int idx = 0; idx < changed.length; idx++) {
            int u = changed[idx][0];
            int v = changed[idx][1];
            adj.get(u).add(new int[] {v, idx});
            adj.get(v).add(new int[] {u, idx});
        }
        enter = new int[n];
        low = new int[n];
        parent = new int[n];
        int[] parentEdge = new int[n];
        int[] nextEdge = new int[n];
        Arrays.fill(enter, -1);
        Arrays.fill(parent, -1);
        Arrays.fill(parentEdge, -1);
        enter[start] = 0;
        int timer = 1;
        int[] dfs = new int[n];
        int top = 0;
        dfs[top++] = start;
        while (top > 0) {
            int v = dfs[top - 1];
            if (nextEdge[v] < adj.get(v).size()) {
                int[] next = adj.get(v).get(nextEdge[v]++);
                int to = next[0];
                int idx = next[1];
                if (idx == parentEdge[v]) continue;
                if (enter[to] == -1) {
                    parent[to] = v;
                    parentEdge[to] = idx;
                    enter[to] = timer;
                    low[to] = timer;
                    timer++;
                    dfs[top++] = to;
                } else {
                    low[v] = Math.min(low[v], enter[to]);
                }
            } else {
                top--;
                if (parent[v] != -1) low[parent[v]] = Math.min(low[parent[v]], low[v]);
            }
        }
    }
}
