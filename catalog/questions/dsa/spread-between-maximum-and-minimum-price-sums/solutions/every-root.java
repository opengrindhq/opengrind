class Solution {
    public long bestSpread(int n, int[][] edges, int[] price) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        long best = 0;
        for (int root = 0; root < n; root++) {
            // sums[u]: the price sum of the path from this root to u.
            long[] sums = new long[n];
            Deque<int[]> stack = new ArrayDeque<>();
            sums[root] = price[root];
            stack.push(new int[] {root, -1});
            while (!stack.isEmpty()) {
                int[] now = stack.pop();
                int u = now[0];
                int parent = now[1];
                for (int v : adj.get(u)) {
                    if (v != parent) {
                        sums[v] = sums[u] + price[v];
                        stack.push(new int[] {v, u});
                    }
                }
            }
            long largest = sums[0];
            long smallest = sums[0];
            for (long total : sums) {
                largest = Math.max(largest, total);
                smallest = Math.min(smallest, total);
            }
            long spread = largest - smallest;
            best = Math.max(best, spread);
        }
        return best;
    }
}
