class Solution {
    public long[] minCostFromEachCity(int n, int[][] roads, int[] appleCost, int k) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] r : roads) {
            adj.get(r[0]).add(new int[]{r[1], r[2]});
            adj.get(r[1]).add(new int[]{r[0], r[2]});
        }
        long[] answer = new long[n];
        for (int start = 0; start < n; start++) {
            long[] dist = new long[n];
            Arrays.fill(dist, Long.MAX_VALUE);
            dist[start] = 0;
            PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
            heap.add(new long[]{0, start});
            while (!heap.isEmpty()) {
                long[] top = heap.poll();
                long d = top[0];
                int u = (int) top[1];
                if (d > dist[u]) continue;
                for (int[] road : adj.get(u)) {
                    int v = road[0], w = road[1];
                    if (d + w < dist[v]) {
                        dist[v] = d + w;
                        heap.add(new long[]{dist[v], v});
                    }
                }
            }
            long best = Long.MAX_VALUE;
            for (int city = 0; city < n; city++) {
                if (dist[city] == Long.MAX_VALUE) continue;
                long total = (k + 1) * dist[city] + appleCost[city];
                best = Math.min(best, total);
            }
            answer[start] = best;
        }
        return answer;
    }
}
