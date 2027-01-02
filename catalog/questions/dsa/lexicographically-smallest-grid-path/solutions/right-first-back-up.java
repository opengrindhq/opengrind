class Solution {
    public List<List<Integer>> lexSmallestPath(int[][] grid) {
        List<List<Integer>> route = new ArrayList<>();
        if (!walk(grid, 0, 0, route)) return Arrays.asList(Arrays.asList(-1, -1));
        return route;
    }

    // Can a route continue through (r, c)? If so, path is left holding it.
    private boolean walk(int[][] grid, int r, int c, List<List<Integer>> path) {
        int n = grid.length, m = grid[0].length;
        if (r == n || c == m || grid[r][c] == 1) return false;
        path.add(Arrays.asList(r, c));
        if (r == n - 1 && c == m - 1) return true;
        // right first: the smaller next cell
        if (walk(grid, r, c + 1, path) || walk(grid, r + 1, c, path)) return true;
        path.remove(path.size() - 1);  // neither move worked, so back up
        return false;
    }
}
