class Solution {
    public int[] countAtDistance(int n, int[][] edges, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int s = queries[k][0], t = queries[k][1];
            int[] dist = new int[n + 1];
            Arrays.fill(dist, -1);
            dist[s] = 0;
            for (int d = 0; d < t; d++) {
                int far = d + 1;
                for (int[] e : edges) {
                    int u = e[0], v = e[1];
                    if (dist[u] == d && dist[v] < 0) {
                        dist[v] = far;
                    } else if (dist[v] == d && dist[u] < 0) {
                        dist[u] = far;
                    }
                }
            }
            int count = 0;
            for (int i = 1; i <= n; i++) {
                if (dist[i] == t) count++;
            }
            answers[k] = count;
        }
        return answers;
    }
}
