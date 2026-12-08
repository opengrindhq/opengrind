class Solution {
    public int countOddWeightWays(int n, int[][] edges) {
        final long MOD = 1000000007L;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] edge : edges) {
            adj.get(edge[0]).add(edge[1]);
            adj.get(edge[1]).add(edge[0]);
        }
        int[] depth = new int[n + 1];
        Arrays.fill(depth, -1);
        depth[1] = 0;
        ArrayDeque<Integer> pending = new ArrayDeque<>();
        pending.add(1);
        int deepest = 0;
        while (!pending.isEmpty()) {
            int node = pending.poll();
            deepest = Math.max(deepest, depth[node]);
            for (int nxt : adj.get(node)) {
                if (depth[nxt] < 0) {
                    depth[nxt] = depth[node] + 1;
                    pending.add(nxt);
                }
            }
        }
        long ans = 1, base = 2;
        int steps = deepest - 1;
        while (steps > 0) {
            if ((steps & 1) == 1) ans = ans * base % MOD;
            base = base * base % MOD;
            steps >>= 1;
        }
        return (int) ans;
    }
}
