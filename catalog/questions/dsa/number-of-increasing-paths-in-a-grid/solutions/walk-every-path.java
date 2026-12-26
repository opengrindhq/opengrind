class Solution {
    public int countPaths(int[][] grid) {
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int m = grid.length, n = grid[0].length;
        long[][] starts = new long[m][n]; // paths that start at each cell
        long[][] walked = new long[m][n]; // times each cell is walked onto
        long total = 0;
        for (int si = 0; si < m; si++) {
            for (int sj = 0; sj < n; sj++) {
                // Walk every increasing path that starts here, one cell at a time.
                long found = 0;
                ArrayDeque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[] {si, sj});
                while (!stack.isEmpty()) {
                    int[] cell = stack.pop();
                    int i = cell[0], j = cell[1];
                    found++; // one more path, ending on this cell
                    walked[i][j]++;
                    for (int[] s : steps) {
                        int a = i + s[0], b = j + s[1];
                        if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] > grid[i][j]) stack.push(new int[] {a, b});
                    }
                }
                total += found;
                starts[si][sj] = found;
            }
        }
        return (int) (total % 1_000_000_007L);
    }
}
