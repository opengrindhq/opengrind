class Solution {
    public int[] timeTaken(int[][] edges) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] cost = new int[n];
        for (int v = 0; v < n; v++) cost[v] = (v % 2 == 1) ? 1 : 2;
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int count = 0;
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(0);
        seen[0] = true;
        while (!todo.isEmpty()) {
            int x = todo.pop();
            order[count++] = x;
            for (int y : adj.get(x)) {
                if (!seen[y]) {
                    seen[y] = true;
                    parent[y] = x;
                    todo.push(y);
                }
            }
        }
        int[] down = new int[n];
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            int p = parent[v];
            if (p >= 0) {
                int through = cost[v] + down[v];
                down[p] = Math.max(down[p], through);
            }
        }
        int[] up = new int[n];
        for (int idx = 0; idx < n; idx++) {
            int u = order[idx];
            int best = 0, second = 0, bestChild = -1;
            for (int c : adj.get(u)) {
                if (c == parent[u]) continue;
                int through = cost[c] + down[c];
                if (through > best) {
                    second = best;
                    best = through;
                    bestChild = c;
                } else if (through > second) {
                    second = through;
                }
            }
            for (int c : adj.get(u)) {
                if (c == parent[u]) continue;
                int other = (c == bestChild) ? second : best;
                int longer = Math.max(up[u], other);
                up[c] = cost[u] + longer;
            }
        }
        int[] times = new int[n];
        for (int v = 0; v < n; v++) times[v] = Math.max(down[v], up[v]);
        return times;
    }
}
