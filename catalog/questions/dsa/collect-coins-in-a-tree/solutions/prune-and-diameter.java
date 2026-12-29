class Solution {
    public int collectCoins(int[] coins, int[][] edges) {
        int n = coins.length;
        boolean hasCoin = false;
        for (int coin : coins) {
            if (coin == 1) hasCoin = true;
        }
        if (!hasCoin) return 0;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] links = new int[n];
        for (int node = 0; node < n; node++) links[node] = adj.get(node).size();
        boolean[] kept = new boolean[n];
        Arrays.fill(kept, true);
        Deque<Integer> stack = new ArrayDeque<>();
        for (int node = 0; node < n; node++) {
            if (links[node] == 1 && coins[node] == 0) stack.push(node);
        }
        while (!stack.isEmpty()) {
            int leaf = stack.pop();
            kept[leaf] = false;
            for (int near : adj.get(leaf)) {
                if (kept[near]) {
                    links[near]--;
                    if (links[near] == 1 && coins[near] == 0) stack.push(near);
                }
            }
        }
        // What is left is the smallest connected part that holds every coin.
        int edgesLeft = -1;
        int first = -1;
        for (int node = 0; node < n; node++) {
            if (kept[node]) {
                if (first < 0) first = node;
                edgesLeft++;
            }
        }
        int end = farthest(adj, kept, first)[0];
        int diameter = farthest(adj, kept, end)[1];
        return 2 * edgesLeft - diameter;
    }

    private int[] farthest(List<List<Integer>> adj, boolean[] kept, int start) {
        int[] dist = new int[kept.length];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        int far = start;
        while (!queue.isEmpty()) {
            int node = queue.poll();
            far = node;  // nearest nodes come first, so the last one taken is a farthest
            for (int near : adj.get(node)) {
                if (kept[near] && dist[near] < 0) {
                    dist[near] = dist[node] + 1;
                    queue.add(near);
                }
            }
        }
        return new int[]{far, dist[far]};
    }
}
