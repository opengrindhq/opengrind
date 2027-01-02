class Solution {
    public int[][] diagonalGap(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] answer = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                Set<Integer> up = new HashSet<>(), down = new HashSet<>();
                for (int a = r - 1, b = c - 1; a >= 0 && b >= 0; a--, b--) up.add(grid[a][b]);
                for (int a = r + 1, b = c + 1; a < m && b < n; a++, b++) down.add(grid[a][b]);
                answer[r][c] = Math.abs(up.size() - down.size());
            }
        }
        return answer;
    }
}
