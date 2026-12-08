class Solution {
    public int earliestTime(int n, int[][] edges, int k) {
        int[][] e = edges.clone();
        Arrays.sort(e, (x, y) -> Integer.compare(x[0], y[0]));
        int m = e.length;
        if (!good(n, e, m, k)) return -1;
        int lo = 0, hi = m - 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (good(n, e, mid + 1, k)) hi = mid;
            else lo = mid + 1;
        }
        return e[lo][0];
    }

    private boolean good(int n, int[][] e, int count, int k) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < count; i++) {
            adj.get(e[i][1]).add(e[i][2]);
            adj.get(e[i][2]).add(e[i][1]);
        }
        for (int s = 0; s < n; s++) {
            int[] dist = new int[n];
            Arrays.fill(dist, -1);
            int[] queue = new int[n];
            int head = 0, tail = 0;
            dist[s] = 0;
            queue[tail++] = s;
            while (head < tail) {
                int u = queue[head++];
                for (int v : adj.get(u)) {
                    if (dist[v] < 0) {
                        dist[v] = dist[u] + 1;
                        queue[tail++] = v;
                    }
                }
            }
            if (tail < n || dist[queue[tail - 1]] > k) return false;
        }
        return true;
    }
}
