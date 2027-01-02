class Solution {
    public int[][] diagonalGap(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] answer = new int[m][n];
        List<int[]> starts = new ArrayList<>();
        for (int c = 0; c < n; c++) starts.add(new int[] {0, c});
        for (int r = 1; r < m; r++) starts.add(new int[] {r, 0});
        for (int[] start : starts) {
            List<int[]> cells = new ArrayList<>();
            List<Integer> values = new ArrayList<>();
            for (int r = start[0], c = start[1]; r < m && c < n; r++, c++) {
                cells.add(new int[] {r, c});
                values.add(grid[r][c]);
            }
            int size = values.size();

            // above[k]: how many distinct values come before cell k on this diagonal.
            int[] above = new int[size];
            Set<Integer> seen = new HashSet<>();
            for (int k = 0; k < size; k++) {
                above[k] = seen.size();
                seen.add(values.get(k));
            }

            // below[k]: how many distinct values come after it. Start again with nothing seen.
            int[] below = new int[size];
            seen = new HashSet<>();
            for (int j = size - 1; j >= 0; j--) {
                below[j] = seen.size();
                seen.add(values.get(j));
            }

            for (int i = 0; i < size; i++) {
                int r = cells.get(i)[0], c = cells.get(i)[1];
                answer[r][c] = Math.abs(above[i] - below[i]);
            }
        }
        return answer;
    }
}
