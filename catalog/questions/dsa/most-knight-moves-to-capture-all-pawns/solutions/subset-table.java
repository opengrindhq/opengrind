class Solution {
    // Fewest knight moves from (sx, sy) to every cell, stored as row * 50 + column.
    private int[] knightDistances(int sx, int sy) {
        int[] dist = new int[2500];
        Arrays.fill(dist, -1);
        int[] dx = {1, 2, 2, 1, -1, -2, -2, -1};
        int[] dy = {2, 1, -1, -2, -2, -1, 1, 2};
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        dist[sx * 50 + sy] = 0;
        queue.add(sx * 50 + sy);
        while (!queue.isEmpty()) {
            int cur = queue.poll();
            int x = cur / 50, y = cur % 50;
            for (int k = 0; k < 8; k++) {
                int nx = x + dx[k], ny = y + dy[k];
                if (nx >= 0 && nx < 50 && ny >= 0 && ny < 50 && dist[nx * 50 + ny] < 0) {
                    dist[nx * 50 + ny] = dist[cur] + 1;
                    queue.add(nx * 50 + ny);
                }
            }
        }
        return dist;
    }

    public int maxMoves(int kx, int ky, int[][] positions) {
        int n = positions.length;
        int[][] nodes = new int[n + 1][];
        nodes[0] = new int[]{kx, ky};
        for (int i = 0; i < n; i++) nodes[i + 1] = positions[i];
        int[][] cost = new int[n + 1][n + 1];
        for (int a = 0; a <= n; a++) {
            int[] d = knightDistances(nodes[a][0], nodes[a][1]);
            for (int b = 0; b <= n; b++) cost[a][b] = d[nodes[b][0] * 50 + nodes[b][1]];
        }
        int full = (1 << n) - 1;
        int[][] value = new int[1 << n][];
        value[0] = new int[n + 1];
        for (int mask = 1; mask <= full; mask++) {
            boolean adaTurn = (n - Integer.bitCount(mask)) % 2 == 0;
            value[mask] = new int[n + 1];
            for (int pos = 0; pos <= n; pos++) {
                if (pos > 0 && ((mask >> (pos - 1)) & 1) == 1) continue;
                boolean found = false;
                int best = 0;
                for (int j = 0; j < n; j++) {
                    if (((mask >> j) & 1) == 0) continue;
                    int v = cost[pos][j + 1] + value[mask ^ (1 << j)][j + 1];
                    if (!found || (adaTurn ? v > best : v < best)) {
                        best = v;
                        found = true;
                    }
                }
                value[mask][pos] = best;
            }
        }
        return value[full][0];
    }
}
