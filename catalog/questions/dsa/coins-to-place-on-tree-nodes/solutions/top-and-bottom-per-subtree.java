class Solution {
    public long[] placedCoins(int[][] edges, int[] cost) {
        int n = cost.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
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
        int[] size = new int[n];
        Arrays.fill(size, 1);
        List<Integer>[] top = new List[n];
        List<Integer>[] low = new List[n];
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            Set<Integer> pool = new HashSet<>();
            pool.add(v);
            for (int w : adj.get(v)) {
                if (w != parent[v]) {
                    size[v] += size[w];
                    pool.addAll(top[w]);
                    pool.addAll(low[w]);
                }
            }
            List<Integer> ranked = new ArrayList<>(pool);
            ranked.sort(Comparator.comparingInt(x -> cost[x]));
            low[v] = new ArrayList<>(ranked.subList(0, Math.min(2, ranked.size())));
            top[v] = new ArrayList<>(ranked.subList(Math.max(0, ranked.size() - 3), ranked.size()));
        }
        long[] coins = new long[n];
        for (int u = 0; u < n; u++) {
            if (size[u] < 3) {
                coins[u] = 1;
                continue;
            }
            List<Integer> hi = top[u];
            List<Integer> lo = low[u];
            long third = cost[hi.get(0)], second = cost[hi.get(1)], largest = cost[hi.get(2)];
            long smallest = cost[lo.get(0)], nextSmallest = cost[lo.get(1)];
            long productTop = largest * second * third;
            long productMixed = largest * smallest * nextSmallest;
            coins[u] = Math.max(0, Math.max(productTop, productMixed));
        }
        return coins;
    }
}
