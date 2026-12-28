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
        long total = 0;
        for (int s = 1; s <= n; s++) {
            int[] dist = new int[n + 1];
            Arrays.fill(dist, -1);  // -1: not reached by type 1 edges
            dist[s] = 0;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(s);
            while (!stack.isEmpty()) {
                int x = stack.pop();
                for (int[] edge : adj.get(x)) {
                    int y = edge[0];
                    if (dist[y] < 0) {
                        dist[y] = dist[x] + edge[1];
                        stack.push(y);
                    }
                }
            }
            long added = 0;
            for (int t = s + 1; t <= n; t++) {  // only larger numbers, so each pair counts once
                if (dist[t] >= 0) added += dist[t];
            }
            total += added;
        }
        return (int) (total % MOD);
    }
}
