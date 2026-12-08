class Solution {
    public int collectCoins(int[] coins, int[][] edges) {
        int n = coins.length;
        boolean hasCoin = false;
        for (int c : coins) {
            if (c == 1) hasCoin = true;
        }
        if (!hasCoin) return 0;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        int[] deg = new int[n];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        boolean[] alive = new boolean[n];
        Arrays.fill(alive, true);
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            if (deg[i] <= 1 && coins[i] == 0) stack.push(i);
        }
        while (!stack.isEmpty()) {
            int u = stack.pop();
            alive[u] = false;
            for (int v : adj.get(u)) {
                if (alive[v]) {
                    deg[v]--;
                    if (deg[v] == 1 && coins[v] == 0) stack.push(v);
                }
            }
        }
        int start = -1, count = 0;
        for (int i = 0; i < n; i++) {
            if (alive[i]) {
                if (start < 0) start = i;
                count++;
            }
        }
        int[] first = farthest(adj, alive, start, n);
        int[] second = farthest(adj, alive, first[0], n);
        return 2 * (count - 1) - second[1];
    }

    private int[] farthest(List<List<Integer>> adj, boolean[] alive, int src, int n) {
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        int[] queue = new int[n];
        int head = 0, tail = 0;
        queue[tail++] = src;
        dist[src] = 0;
        while (head < tail) {
            int x = queue[head++];
            for (int y : adj.get(x)) {
                if (alive[y] && dist[y] < 0) {
                    dist[y] = dist[x] + 1;
                    queue[tail++] = y;
                }
            }
        }
        int last = queue[tail - 1];
        return new int[]{last, dist[last]};
    }
}
