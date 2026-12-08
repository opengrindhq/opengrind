class Solution {
    public int nearestExit(char[][] maze, int[] entrance) {
        int rows = maze.length, cols = maze[0].length;
        boolean[][] seen = new boolean[rows][cols];
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        // Each queue entry is {row, col, steps}.
        Deque<int[]> queue = new ArrayDeque<>();
        seen[entrance[0]][entrance[1]] = true;
        queue.add(new int[]{entrance[0], entrance[1], 0});
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1], steps = cur[2];
            // The entrance is at distance 0 and does not count as an exit.
            if (steps > 0 && (r == 0 || r == rows - 1 || c == 0 || c == cols - 1)) {
                return steps;
            }
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && maze[nr][nc] == '.') {
                    seen[nr][nc] = true;
                    queue.add(new int[]{nr, nc, steps + 1});
                }
            }
        }
        return -1;
    }
}
