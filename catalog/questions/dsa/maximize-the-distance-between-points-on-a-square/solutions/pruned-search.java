class Solution {
    public int maxMinDistance(int side, int[][] points, int k) {
        int n = points.length;
        int[][] dist = new int[n][n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                dist[i][j] = Math.abs(points[i][0] - points[j][0]) + Math.abs(points[i][1] - points[j][1]);
        int[] best = {0};
        search(dist, k, 0, new int[k], 0, Integer.MAX_VALUE, best);
        return best[0];
    }

    private void search(int[][] dist, int k, int start, int[] chosen, int size, int current, int[] best) {
        int n = dist.length;
        if (size == k) {
            best[0] = Math.max(best[0], current);
            return;
        }
        for (int i = start; i < n; i++) {
            if (n - i < k - size) break;
            int next = current;
            for (int t = 0; t < size; t++) next = Math.min(next, dist[i][chosen[t]]);
            if (next <= best[0]) continue;
            chosen[size] = i;
            search(dist, k, i + 1, chosen, size + 1, next, best);
        }
    }
}
