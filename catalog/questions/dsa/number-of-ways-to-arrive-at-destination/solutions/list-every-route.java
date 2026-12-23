class Solution {
    private int n;
    private List<int[]>[] adj;
    private boolean[] visited;
    private long best;
    private long ways;

    public int countPaths(int n, int[][] roads) {
        final long MOD = 1_000_000_007L;
        final long INF = Long.MAX_VALUE;
        this.n = n;
        adj = new ArrayList[n];
        for (int i = 0; i < n; i++) {
            adj[i] = new ArrayList<>();
        }
        for (int[] road : roads) {
            adj[road[0]].add(new int[] {road[1], road[2]});
            adj[road[1]].add(new int[] {road[0], road[2]});
        }
        best = INF;
        ways = 0;
        visited = new boolean[n];
        visited[0] = true;
        walk(0, 0);
        return (int) (ways % MOD);
    }

    private void walk(int node, long time) {
        if (node == n - 1) {
            long total = time; // the minutes this whole route takes
            if (total < best) {
                best = total;
                ways = 1;
            } else if (total == best) {
                ways++;
            }
            return;
        }
        for (int[] edge : adj[node]) {
            int nxt = edge[0];
            int t = edge[1];
            if (!visited[nxt]) {
                visited[nxt] = true;
                walk(nxt, time + t);
                visited[nxt] = false;
            }
        }
    }
}
