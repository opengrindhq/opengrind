class Solution {
    private static final long MOD = 1000000007L;

    public int countPaths(String[] grid) {
        int n = grid.length;
        int last = n - 1;
        long answer = 0;
        for (int start = 0; start < n; start++) {
            if (grid[last].charAt(start) == '.') answer = (answer + walk(grid, last, start)) % MOD;
        }
        return (int) answer;
    }

    // How many ways to go on from this empty cell until the path stops.
    private long walk(String[] grid, int row, int col) {
        int last = grid.length - 1;
        if (col == last) return 1; // the rightmost column: the path stops here
        long paths = 0;
        if (row > 0 && grid[row - 1].charAt(col) == '.') paths += walk(grid, row - 1, col);
        if (grid[row].charAt(col + 1) == '.') paths += walk(grid, row, col + 1);
        return paths % MOD;
    }
}
