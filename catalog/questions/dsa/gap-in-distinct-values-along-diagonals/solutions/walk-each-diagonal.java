class Solution {
    public int[][] diagonalGap(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] answer = new int[m][n];
        List<int[]> starts = new ArrayList<>();
        for (int c = 0; c < n; c++) starts.add(new int[] {0, c});
        for (int r = 1; r < m; r++) starts.add(new int[] {r, 0});
        for (int[] start : starts) {
            List<int[]> cells = new ArrayList<>();
            for (int r = start[0], c = start[1]; r < m && c < n; r++, c++) cells.add(new int[] {r, c});
            int len = cells.size();
            int[] above = new int[len], below = new int[len];
            Set<Integer> seen = new HashSet<>();
            for (int k = 0; k < len; k++) {
                int[] cell = cells.get(k);
                above[k] = seen.size();
                seen.add(grid[cell[0]][cell[1]]);
            }
            seen.clear();
            for (int k = len - 1; k >= 0; k--) {
                int[] cell = cells.get(k);
                below[k] = seen.size();
                seen.add(grid[cell[0]][cell[1]]);
            }
            for (int k = 0; k < len; k++) {
                int[] cell = cells.get(k);
                answer[cell[0]][cell[1]] = Math.abs(above[k] - below[k]);
            }
        }
        return answer;
    }
}
