class Solution {
    private List<int[]>[] adj;
    private long best = Long.MAX_VALUE;
    private boolean[] answer;
    private int[] route;
    private int[] used;

    private void finish(int depth, long total) {
        if (total < best) {
            best = total;
            Arrays.fill(answer, false);
        }
        if (total == best) {
            for (int k = 0; k < depth; k++) answer[used[k]] = true;
        }
    }

    private boolean onRoute(int v, int depth) {
        for (int k = 0; k <= depth; k++) {
            if (route[k] == v) return true;
        }
        return false;
    }

    private void walk(int node, int depth, long total) {
        if (node == adj.length - 1) {
            finish(depth, total);
            return;
        }
        for (int[] edge : adj[node]) {
            int v = edge[0], w = edge[1], i = edge[2];
            if (onRoute(v, depth)) continue;
            used[depth] = i;
            route[depth + 1] = v;
            walk(v, depth + 1, total + w);
        }
    }

    public boolean[] markShortestEdges(int n, int[][] edges) {
        adj = new ArrayList[n];
        for (int i = 0; i < n; i++) adj[i] = new ArrayList<>();
        for (int i = 0; i < edges.length; i++) {
            int a = edges[i][0], b = edges[i][1], w = edges[i][2];
            adj[a].add(new int[]{b, w, i});
            adj[b].add(new int[]{a, w, i});
        }
        answer = new boolean[edges.length];
        route = new int[n];
        used = new int[n];
        walk(0, 0, 0);
        return answer;
    }
}
