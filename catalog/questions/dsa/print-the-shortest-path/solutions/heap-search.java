class Solution {
    public int[] shortestRoute(int n, int[][] edges) {
        List<int[]>[] graph = new ArrayList[n + 1];
        for (int i = 0; i <= n; i++) graph[i] = new ArrayList<>();
        for (int[] road : edges) {
            graph[road[0]].add(new int[] {road[1], road[2]});
            graph[road[1]].add(new int[] {road[0], road[2]});
        }
        long[] best = new long[n + 1];
        Arrays.fill(best, Long.MAX_VALUE);
        int[] cameFrom = new int[n + 1];
        PriorityQueue<long[]> heap = new PriorityQueue<>((x, y) -> Long.compare(x[0], y[0]));
        best[1] = 0;
        heap.add(new long[] {0, 1});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long dist = top[0];
            int town = (int) top[1];
            if (dist > best[town]) continue;
            for (int[] road : graph[town]) {
                int nxt = road[0];
                long arrival = dist + road[1];
                if (arrival < best[nxt]) {
                    best[nxt] = arrival;
                    cameFrom[nxt] = town;
                    heap.add(new long[] {arrival, nxt});
                }
            }
        }
        if (best[n] == Long.MAX_VALUE) return new int[] {-1};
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
