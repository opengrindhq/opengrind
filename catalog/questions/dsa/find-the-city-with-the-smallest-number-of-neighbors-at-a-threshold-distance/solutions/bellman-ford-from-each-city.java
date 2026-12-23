class Solution {
    public int findTheCity(int n, int[][] edges, int distanceThreshold) {
        final int INF = 1000000000;
        int bestCity = -1, bestCount = n;
        for (int src = 0; src < n; src++) {
            int[] dist = new int[n];
            Arrays.fill(dist, INF);
            dist[src] = 0;
            // Relax every road, n - 1 rounds, so every shortest trip from src is found.
            for (int pass = 0; pass < n - 1; pass++)
                for (int[] e : edges) {
                    int a = e[0], b = e[1], w = e[2];
                    if (dist[a] + w < dist[b]) dist[b] = dist[a] + w;
                    if (dist[b] + w < dist[a]) dist[a] = dist[b] + w;
                }
            List<Integer> close = new ArrayList<>();
            for (int j = 0; j < n; j++)
                if (j != src && dist[j] <= distanceThreshold) close.add(j);
            int count = close.size();
            if (count <= bestCount) {
                bestCity = src;
                bestCount = count;
            }
        }
        return bestCity;
    }
}
