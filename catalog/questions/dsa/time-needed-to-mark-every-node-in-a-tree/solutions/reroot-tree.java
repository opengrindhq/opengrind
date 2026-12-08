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
            int v = todo.pop();
            order[count++] = v;
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    todo.push(w);
                }
            }
        }
        int[] down = new int[n];
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            int p = parent[v];
            if (p >= 0) down[p] = Math.max(down[p], cost[v] + down[v]);
        }
        int[] up = new int[n];
        for (int idx = 0; idx < n; idx++) {
            int v = order[idx];
            int best = 0, second = 0, bestChild = -1;
            for (int c : adj.get(v)) {
                if (c == parent[v]) continue;
                int val = cost[c] + down[c];
                if (val > best) {
                    second = best;
                    best = val;
                    bestChild = c;
                } else if (val > second) {
                    second = val;
                }
            }
            for (int c : adj.get(v)) {
                if (c == parent[v]) continue;
                int other = (c == bestChild) ? second : best;
                up[c] = cost[v] + Math.max(up[v], other);
            }
        }
        int[] times = new int[n];
        for (int v = 0; v < n; v++) times[v] = Math.max(down[v], up[v]);
        return times;
    }
}
