class Solution {
    public int earliestArrival(int n, int[][] channels, int source, int dest) {
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] c : channels) {
            adj.get(c[0]).add(new int[]{c[1], c[2]});
            adj.get(c[1]).add(new int[]{c[0], c[2]});
        }
        int inf = Integer.MAX_VALUE;
        int[] arrive = new int[n];
        Arrays.fill(arrive, inf);
        arrive[source] = 0;
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> Integer.compare(x[0], y[0]));
        heap.add(new int[]{0, source});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int time = top[0], u = top[1];
            if (time > arrive[u]) continue;
            if (u == dest) return time;
            for (int[] e : adj.get(u)) {
                int v = e[0], t = e[1];
                int when = Math.max(time, t);
                if (when < arrive[v]) {
                    arrive[v] = when;
                    heap.add(new int[]{when, v});
                }
            }
        }
        return -1;
    }
}
