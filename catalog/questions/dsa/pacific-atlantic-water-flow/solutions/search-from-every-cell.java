class Solution {
    public List<List<Integer>> pacificAtlantic(int[][] heights) {
        int rows = heights.length, cols = heights[0].length;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        List<List<Integer>> result = new ArrayList<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                // Search downhill from this one cell, starting from nothing each time.
                boolean[][] reached = new boolean[rows][cols];
                reached[r][c] = true;
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[] {r, c});
                while (!stack.isEmpty()) {
                    int[] cur = stack.pop();
                    int x = cur[0], y = cur[1];
                    // A side neighbour not reached yet and not higher takes this cell's water.
                    List<int[]> joined = new ArrayList<>();
                    for (int k = 0; k < 4; k++) {
                        int nx = x + dr[k], ny = y + dc[k];
                        if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !reached[nx][ny]
                                && heights[nx][ny] <= heights[x][y]) {
                            joined.add(new int[] {nx, ny});
                        }
                    }
                    for (int[] cell : joined) {
                        reached[cell[0]][cell[1]] = true;
                        stack.push(cell);
                    }
                }
                boolean toPacific = false, toAtlantic = false;
                for (int x = 0; x < rows; x++) {
                    for (int y = 0; y < cols; y++) {
                        if (!reached[x][y]) continue;
                        if (x == 0 || y == 0) toPacific = true;
                        if (x == rows - 1 || y == cols - 1) toAtlantic = true;
                    }
                }
                if (toPacific && toAtlantic) result.add(List.of(r, c));
            }
        }
        return result;
    }
}
