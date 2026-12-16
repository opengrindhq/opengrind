class Solution {
    public int numIslands(char[][] grid) {
        int rows = grid.length, cols = grid[0].length, count = 0;
        boolean[][] seen = new boolean[rows][cols];
        int[] dy = {-1, 1, 0, 0};
        int[] dx = {0, 0, -1, 1};
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != '1' || seen[r][c]) continue;
                count++;
                seen[r][c] = true;
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{r, c});
                while (!stack.isEmpty()) {
                    int[] taken = stack.pop();
                    int y = taken[0], x = taken[1];
                    // Land on one of its four sides that nobody marked yet joins the island.
                    List<int[]> joined = new ArrayList<>();
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dy[k], nx = x + dx[k];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == '1' && !seen[ny][nx]) {
                            joined.add(new int[]{ny, nx});
                        }
                    }
                    for (int[] cell : joined) {
                        seen[cell[0]][cell[1]] = true;
                        stack.push(cell);
                    }
                }
            }
        }
        return count;
    }
}
