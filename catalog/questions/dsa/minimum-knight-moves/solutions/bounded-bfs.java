class Solution {
    public int minKnightMoves(int x, int y) {
        int margin = 4; // room for a route that swings past the origin or the target
        int loX = Math.min(0, x) - margin, hiX = Math.max(0, x) + margin;
        int loY = Math.min(0, y) - margin, hiY = Math.max(0, y) + margin;
        int w = hiX - loX + 1, h = hiY - loY + 1;
        int[][] jumps = {{1, 2}, {2, 1}, {2, -1}, {1, -2}, {-1, -2}, {-2, -1}, {-2, 1}, {-1, 2}};
        int[][] dist = new int[w][h]; // the fewest moves to each square; -1 is no number yet
        for (int[] column : dist) Arrays.fill(column, -1);
        dist[0 - loX][0 - loY] = 0;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{0, 0});
        while (!queue.isEmpty()) {
            int[] square = queue.poll();
            int cx = square[0], cy = square[1];
            int moves = dist[cx - loX][cy - loY];
            if (cx == x && cy == y) return moves;
            for (int[] jump : jumps) {
                int nx = cx + jump[0], ny = cy + jump[1];
                if (nx < loX || nx > hiX || ny < loY || ny > hiY) continue;
                if (dist[nx - loX][ny - loY] != -1) continue;
                dist[nx - loX][ny - loY] = moves + 1;
                queue.add(new int[]{nx, ny});
            }
        }
        return -1;
    }
}
