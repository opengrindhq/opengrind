class Solution {
    public int minClosedWalk(int n, int[][] roads) {
        List<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int i = 0; i < roads.length; i++) {
            int x = roads[i][0], y = roads[i][1], w = roads[i][2];
            adj[x].add(new int[]{y, w, i});
            adj[y].add(new int[]{x, w, i});
        }
        final int INF = Integer.MAX_VALUE / 2;
        int best = -1;
        for (int skip = 0; skip < roads.length; skip++) {
            int u = roads[skip][0], v = roads[skip][1], w = roads[skip][2];
            int[] dist = new int[n];
            Arrays.fill(dist, INF);
            dist[u] = 0;
            PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> a[0] - b[0]);
            heap.add(new int[]{0, u});
            while (!heap.isEmpty()) {
                int[] top = heap.poll();
                int d = top[0], x = top[1];
                if (d > dist[x]) continue;
                for (int[] e : adj[x]) {
                    if (e[2] == skip) continue;
                    if (d + e[1] < dist[e[0]]) {
                        dist[e[0]] = d + e[1];
                        heap.add(new int[]{dist[e[0]], e[0]});
                    }
                }
            }
            if (dist[v] < INF) {
                int total = w + dist[v];
                if (best == -1 || total < best) best = total;
            }
        }
        return best;
    }
}
