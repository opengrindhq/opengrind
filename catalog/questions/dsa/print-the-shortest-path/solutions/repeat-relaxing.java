class Solution {
    public int[] shortestRoute(int n, int[][] edges) {
        final long INF = Long.MAX_VALUE;
        int[] cameFrom = new int[n + 1];
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[1] = 0;
        for (int pass = 0; pass < n - 1; pass++) {
            for (int[] road : edges) {
                int a = road[0], b = road[1], w = road[2];
                for (int[] way : new int[][] {{a, b}, {b, a}}) {
                    int u = way[0], v = way[1];
                    if (best[u] != INF && best[u] + w < best[v]) {
                        cameFrom[v] = u;
                        best[v] = best[u] + w;
                    }
                }
            }
        }
        if (best[n] == INF) return new int[] {-1};
        List<Integer> route = new ArrayList<>();
        for (int t = n; t != 1; t = cameFrom[t]) route.add(t);
        route.add(1);
        Collections.reverse(route);
        int[] answer = new int[route.size() + 1];
        answer[0] = (int) best[n];
        for (int i = 0; i < route.size(); i++) answer[i + 1] = route.get(i);
        return answer;
    }
}
