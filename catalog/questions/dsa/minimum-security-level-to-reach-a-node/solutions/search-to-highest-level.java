class Solution {
    public int minSecurityLevel(int n, int[][] edges, int u, int v) {
        List<int[]>[] adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        int highest = 0;
        for (int[] e : edges) {
            adj[e[0]].add(e);
            highest = Math.max(highest, e[2]);
        }
        int lo = 0, hi = highest + 1;
        if (!reach(adj, n, u, hi).contains(v)) return -1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            List<Integer> reached = reach(adj, n, u, mid);
            if (reached.contains(v)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }

    private List<Integer> reach(List<int[]>[] adj, int n, int u, int limit) {
        boolean[] seen = new boolean[n];
        seen[u] = true;
        List<Integer> queue = new ArrayList<>();
        queue.add(u);
        for (int i = 0; i < queue.size(); i++) {
            int x = queue.get(i);
            for (int[] e : adj[x]) {
                int y = e[1], level = e[2];
                if (level < limit && !seen[y]) {
                    seen[y] = true;
                    queue.add(y);
                }
            }
        }
        return queue;
    }
}
