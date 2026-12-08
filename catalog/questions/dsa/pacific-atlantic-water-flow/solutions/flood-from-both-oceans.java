class Solution {
    private int[][] heights;
    private int rows;
    private int cols;

    public List<List<Integer>> pacificAtlantic(int[][] heights) {
        this.heights = heights;
        rows = heights.length;
        cols = heights[0].length;
        List<int[]> pacific = new ArrayList<>();
        for (int c = 0; c < cols; c++) pacific.add(new int[] {0, c});
        for (int r = 1; r < rows; r++) pacific.add(new int[] {r, 0});
        List<int[]> atlantic = new ArrayList<>();
        for (int c = 0; c < cols; c++) atlantic.add(new int[] {rows - 1, c});
        for (int r = 0; r < rows - 1; r++) atlantic.add(new int[] {r, cols - 1});

        boolean[][] fromPacific = climb(pacific);
        boolean[][] fromAtlantic = climb(atlantic);
        List<List<Integer>> result = new ArrayList<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (fromPacific[r][c] && fromAtlantic[r][c]) {
                    result.add(List.of(r, c));
                }
            }
        }
        return result;
    }

    // Water flows downhill, so climbing uphill from the ocean finds every cell that drains into it.
    private boolean[][] climb(List<int[]> starts) {
        boolean[][] reached = new boolean[rows][cols];
        Deque<int[]> stack = new ArrayDeque<>();
        for (int[] s : starts) {
            reached[s[0]][s[1]] = true;
            stack.push(s);
        }
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!stack.isEmpty()) {
            int[] cur = stack.pop();
            int x = cur[0], y = cur[1];
            for (int k = 0; k < 4; k++) {
                int nx = x + dr[k], ny = y + dc[k];
                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !reached[nx][ny]
                        && heights[nx][ny] >= heights[x][y]) {
                    reached[nx][ny] = true;
                    stack.push(new int[] {nx, ny});
                }
            }
        }
        return reached;
    }
}
