class Solution {
    public int sumGoodPaths(int n, int[][] edges) {
        long MOD = 1000000007L;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            if (e[2] == 1) {
                adj.get(e[0]).add(new int[]{e[1], e[3]});
                adj.get(e[1]).add(new int[]{e[0], e[3]});
            }
        }
        boolean[] seen = new boolean[n + 1];
        int[] parent = new int[n + 1];
        int[] parentWeight = new int[n + 1];
        long[] size = new long[n + 1];
        Arrays.fill(size, 1L);
        long total = 0;
        for (int start = 1; start <= n; start++) {
            if (seen[start]) continue;
            seen[start] = true;
            List<Integer> order = new ArrayList<>();
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(start);
            while (!stack.isEmpty()) {
                int x = stack.pop();
                order.add(x);
                for (int[] edge : adj.get(x)) {
                    int y = edge[0];
                    if (!seen[y]) {
                        seen[y] = true;
                        parent[y] = x;
                        parentWeight[y] = edge[1];
                        stack.push(y);
                    }
                }
            }
            long comp = order.size();
            for (int i = order.size() - 1; i >= 1; i--) {
                int x = order.get(i);
                total = (total + parentWeight[x] * size[x] % MOD * (comp - size[x])) % MOD;
                size[parent[x]] += size[x];
            }
        }
        return (int) total;
    }
}
