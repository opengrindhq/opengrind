class Solution {
    public int magnificentSets(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            adj.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // For each piece (named by its smallest node), the most groups any one start gives.
        int[] best = new int[n + 1];
        for (int start = 1; start <= n; start++) {
            int[] dist = new int[n + 1];
            Arrays.fill(dist, -1);
            int[] queue = new int[n];
            int head = 0, tail = 0;
            dist[start] = 0;
            queue[tail++] = start;
            int piece = start;
            while (head < tail) {
                int v = queue[head++];
                piece = Math.min(piece, v);
                for (int w : adj.get(v)) {
                    if (dist[w] == -1) {
                        dist[w] = dist[v] + 1;
                        queue[tail++] = w;
                    } else if (dist[w] == dist[v]) {
                        // An edge inside one ring closes an odd loop, so no split exists.
                        return -1;
                    }
                }
            }
            int groups = dist[queue[tail - 1]] + 1;
            best[piece] = Math.max(best[piece], groups);
        }
        int total = 0;
        for (int b : best) {
            total += b;
        }
        return total;
    }
}
