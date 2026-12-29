class Solution {
    public int minimumTotalPrice(int n, int[][] edges, int[] price, int[][] trips) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // How many trips pass through each node, both ends included.
        long[] count = new long[n];
        for (int[] t : trips) {
            int[] back = new int[n];
            Arrays.fill(back, -2);  // -2: not reached yet; -1: the start
            back[t[0]] = -1;
            ArrayDeque<Integer> queue = new ArrayDeque<>();
            queue.add(t[0]);
            while (!queue.isEmpty()) {
                int u = queue.poll();
                for (int w : adj.get(u)) {
                    if (back[w] == -2) {
                        back[w] = u;
                        queue.add(w);
                    }
                }
            }
            for (int v = t[1]; v != -1; v = back[v]) count[v]++;
        }
        long[] cost = new long[n];
        for (int v = 0; v < n; v++) cost[v] = count[v] * price[v];
        // Root the tree at 0 and visit children before parents.
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int size = 0;
        ArrayDeque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        seen[0] = true;
        while (!stack.isEmpty()) {
            int u = stack.pop();
            order[size++] = u;
            for (int w : adj.get(u)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    stack.push(w);
                }
            }
        }
        // full[u]: least total for u's subtree when u pays full price. halved[u]: the same when u is halved.
        long[] full = new long[n];
        long[] halved = new long[n];
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            long atFull = cost[u], atHalf = cost[u] / 2;
            for (int w : adj.get(u)) {
                if (w != parent[u]) {
                    long cheaper = Math.min(full[w], halved[w]);
                    atFull += cheaper;
                    atHalf += full[w];
                }
            }
            full[u] = atFull;
            halved[u] = atHalf;
        }
        return (int) Math.min(full[0], halved[0]);
    }
}
