class Solution {
    public int collectCoins(int[] coins, int[][] edges) {
        int n = coins.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int best = 2 * n;
        for (int start = 0; start < n; start++) {
            int[] dist = new int[n];
            int[] parent = new int[n];
            parent[start] = -1;
            int[] order = new int[n];
            order[0] = start;
            int size = 1;
            int last = start;
            for (int i = 0; i < size; i++) {
                int node = order[i];
                if (coins[node] == 1) last = node;  // nearest nodes come first, so this ends on a farthest coin
                for (int near : adj.get(node)) {
                    if (near != parent[node]) {
                        parent[near] = node;
                        dist[near] = dist[node] + 1;
                        order[size++] = near;
                    }
                }
            }
            // An edge is needed when a coin lies past it, seen from start.
            int[] hasCoin = coins.clone();
            int needed = 0;
            for (int i = n - 1; i > 0; i--) {  // farthest first, without the start
                int node = order[i];
                if (hasCoin[node] == 1) {
                    needed++;
                    hasCoin[parent[node]] = 1;
                }
            }
            int once = dist[last];
            int moves = 2 * needed - once;
            best = Math.min(best, moves);
        }
        return best;
    }
}
