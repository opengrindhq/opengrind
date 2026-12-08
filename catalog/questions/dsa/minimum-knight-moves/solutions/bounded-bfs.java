class Solution {
    public int minKnightMoves(int x, int y) {
        int margin = 4;
        int loX = Math.min(0, x) - margin, hiX = Math.max(0, x) + margin;
        int loY = Math.min(0, y) - margin, hiY = Math.max(0, y) + margin;
        int w = hiX - loX + 1, h = hiY - loY + 1;
        int[][] dist = new int[w][h];
        for (int[] row : dist) Arrays.fill(row, -1);
        int[] dxs = {1, 2, 2, 1, -1, -2, -2, -1};
        int[] dys = {2, 1, -1, -2, -2, -1, 1, 2};
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        dist[0 - loX][0 - loY] = 0;
        queue.add(new int[]{0, 0});
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            if (cur[0] == x && cur[1] == y) return dist[x - loX][y - loY];
            for (int k = 0; k < 8; k++) {
                int nx = cur[0] + dxs[k], ny = cur[1] + dys[k];
                if (nx < loX || nx > hiX || ny < loY || ny > hiY) continue;
                if (dist[nx - loX][ny - loY] != -1) continue;
                dist[nx - loX][ny - loY] = dist[cur[0] - loX][cur[1] - loY] + 1;
                queue.add(new int[]{nx, ny});
            }
        }
        return -1;
    }
}
