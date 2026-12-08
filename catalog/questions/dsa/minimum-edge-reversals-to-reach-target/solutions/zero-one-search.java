class Solution {
    public int minReversals(int n, int[][] edges, int start, int target) {
        List<List<Integer>> forward = new ArrayList<>();
        List<List<Integer>> backward = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            forward.add(new ArrayList<>());
            backward.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            forward.get(e[0]).add(e[1]);
            backward.get(e[1]).add(e[0]);
        }
        int INF = Integer.MAX_VALUE;
        int[] dist = new int[n];
        Arrays.fill(dist, INF);
        dist[start] = 0;
        Deque<Integer> dq = new ArrayDeque<>();
        dq.addLast(start);
        while (!dq.isEmpty()) {
            int u = dq.pollFirst();
            for (int v : forward.get(u)) {
                if (dist[u] < dist[v]) {
                    dist[v] = dist[u];
                    dq.addFirst(v);
                }
            }
            for (int w : backward.get(u)) {
                if (dist[u] + 1 < dist[w]) {
                    dist[w] = dist[u] + 1;
                    dq.addLast(w);
                }
            }
        }
        return dist[target] == INF ? -1 : dist[target];
    }
}
