class Solution {
    public void fillDistances(int[][] rooms) {
        final int INF = 2147483647; // an open room with no distance yet
        int m = rooms.length, n = rooms[0].length;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (rooms[r][c] != INF) continue;
                boolean[][] seen = new boolean[m][n];
                seen[r][c] = true;
                Deque<int[]> queue = new ArrayDeque<>();
                queue.add(new int[]{r, c, 0});
                int nearest = INF;
                while (!queue.isEmpty()) {
                    int[] front = queue.poll();
                    int y = front[0], x = front[1], steps = front[2];
                    if (rooms[y][x] == 0) {
                        nearest = steps;
                        break;
                    }
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dr[k], nx = x + dc[k];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && rooms[ny][nx] != -1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            queue.add(new int[]{ny, nx, steps + 1});
                        }
                    }
                }
                rooms[r][c] = nearest;
            }
        }
    }
}
