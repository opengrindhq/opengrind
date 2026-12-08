class Solution {
    public int minSecurityLevel(int n, int[][] edges, int u, int v) {
        List<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int[] e : edges) adj[e[0]].add(e);
        int hi = 1_000_000_001;
        if (!reachable(adj, n, u, v, hi)) return -1;
        int lo = 0;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (reachable(adj, n, u, v, mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private boolean reachable(List<int[]>[] adj, int n, int u, int v, int clearance) {
        boolean[] seen = new boolean[n];
        seen[u] = true;
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(u);
        while (!queue.isEmpty()) {
            int x = queue.poll();
            if (x == v) return true;
            for (int[] e : adj[x]) {
                if (e[2] < clearance && !seen[e[1]]) {
                    seen[e[1]] = true;
                    queue.add(e[1]);
                }
            }
        }
        return false;
    }
}
