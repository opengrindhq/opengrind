class Solution {
    public int[] minimumTime(int n, int[][] edges, int[] disappear) {
        List<List<int[]>> graph = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            graph.add(new ArrayList<>());
        }
        for (int[] edge : edges) {
            graph.get(edge[0]).add(new int[] {edge[1], edge[2]});
            graph.get(edge[1]).add(new int[] {edge[0], edge[2]});
        }
        long unreached = Long.MAX_VALUE;
        long[] arrival = new long[n];
        Arrays.fill(arrival, unreached);
        arrival[0] = 0;
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        heap.add(new long[] {0, 0});
        while (!heap.isEmpty()) {
            long[] top = heap.poll();
            long time = top[0];
            int u = (int) top[1];
            if (time != arrival[u]) {
                continue;
            }
            for (int[] edge : graph.get(u)) {
                int v = edge[0];
                long t = time + edge[1];
                // Arriving at v is valid only strictly before v vanishes.
                if (t < disappear[v] && t < arrival[v]) {
                    arrival[v] = t;
                    heap.add(new long[] {t, v});
                }
            }
        }
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            answer[i] = arrival[i] == unreached ? -1 : (int) arrival[i];
        }
        return answer;
    }
}
