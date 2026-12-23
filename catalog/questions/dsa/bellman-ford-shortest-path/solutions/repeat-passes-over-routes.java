class Solution {
    private static final int INF = 1000000000;

    public int[] shortestDistances(int vertexCount, int[][] edges, int source) {
        // Starting every city at 0 is like a free route into each one. If costs still fall in
        // pass number vertexCount, some loop of routes is negative.
        long[] probe = new long[vertexCount];
        boolean negativeLoop = true;
        for (int i = 0; i < vertexCount; i++) {
            if (!onePass(edges, probe)) {
                negativeLoop = false;
                break;
            }
        }
        if (negativeLoop) return new int[]{-1};

        long[] dist = new long[vertexCount];
        Arrays.fill(dist, INF);
        dist[source] = 0;
        for (int i = 0; i < vertexCount - 1; i++) {
            if (!onePass(edges, dist)) break;
        }
        int[] answer = new int[vertexCount];
        for (int i = 0; i < vertexCount; i++) answer[i] = (int) dist[i];
        return answer;
    }

    // Costs are long because a negative loop can push them below what an int holds.
    private boolean onePass(int[][] edges, long[] cost) {
        boolean changed = false;
        for (int[] e : edges) {
            int u = e[0], v = e[1], w = e[2];
            if (cost[u] != INF && cost[u] + w < cost[v]) {
                cost[v] = cost[u] + w;
                changed = true;
            }
        }
        return changed;
    }
}
