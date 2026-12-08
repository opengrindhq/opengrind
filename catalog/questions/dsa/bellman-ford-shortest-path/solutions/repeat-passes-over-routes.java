class Solution {
    public int[] shortestDistances(int vertexCount, int[][] edges, int source) {
        final int INF = 1000000000;
        // Starting every city at 0 is like a free route into each one. If costs still fall after
        // vertexCount passes, some loop of routes is negative.
        int[] probe = new int[vertexCount];
        boolean negativeLoop = true;
        for (int i = 0; i < vertexCount; i++) {
            if (!onePass(edges, probe, INF)) {
                negativeLoop = false;
                break;
            }
        }
        if (negativeLoop) return new int[]{-1};

        int[] dist = new int[vertexCount];
        Arrays.fill(dist, INF);
        dist[source] = 0;
        for (int i = 0; i < vertexCount - 1; i++) {
            if (!onePass(edges, dist, INF)) break;
        }
        return dist;
    }

    private boolean onePass(int[][] edges, int[] dist, int INF) {
        boolean changed = false;
        for (int[] e : edges) {
            if (dist[e[0]] != INF && dist[e[0]] + e[2] < dist[e[1]]) {
                dist[e[1]] = dist[e[0]] + e[2];
                changed = true;
            }
        }
        return changed;
    }
}
