class Solution {
    public int minCostConnectPoints(int[][] points) {
        int n = points.length;
        long infinity = Long.MAX_VALUE / 4;
        boolean[] inTree = new boolean[n];
        long[] cheapest = new long[n]; // cheapest link from the group to each point
        int[] link = new int[n]; // the group point that cheapest link goes to
        Arrays.fill(cheapest, infinity);
        cheapest[0] = 0;
        long total = 0;
        int u = 0;
        for (int round = 0; round < n; round++) {
            inTree[u] = true;
            total += cheapest[u];
            int next = -1;
            long best = infinity;
            for (int v = 0; v < n; v++) {
                if (!inTree[v]) {
                    long d = Math.abs((long) points[v][0] - points[u][0])
                            + Math.abs((long) points[v][1] - points[u][1]);
                    if (d < cheapest[v]) {
                        cheapest[v] = d;
                        link[v] = u;
                    }
                    if (cheapest[v] < best) {
                        best = cheapest[v];
                        next = v;
                    }
                }
            }
            u = next;
        }
        return (int) total;
    }
}
