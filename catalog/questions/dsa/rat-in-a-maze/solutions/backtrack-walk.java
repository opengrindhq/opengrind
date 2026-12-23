class Solution {
    private static final int[] DR = {1, 0, 0, -1};
    private static final int[] DC = {0, -1, 1, 0};
    private static final char[] NAME = {'D', 'L', 'R', 'U'};

    private void walk(int r, int c, int n, int[][] grid, boolean[][] seen, StringBuilder route, List<String> routes) {
        if (r == n - 1 && c == n - 1) {
            routes.add(route.toString());
            return;
        }
        for (int k = 0; k < 4; k++) {
            int nr = r + DR[k], nc = c + DC[k];
            if (nr < 0 || nr >= n || nc < 0 || nc >= n) continue;
            if (grid[nr][nc] != 1 || seen[nr][nc]) continue;
            seen[nr][nc] = true;
            route.append(NAME[k]);
            walk(nr, nc, n, grid, seen, route, routes);
            seen[nr][nc] = false;  // free the cell, so another route can use it
            route.deleteCharAt(route.length() - 1);
        }
    }

    public List<String> findPaths(int[][] grid) {
        int n = grid.length;
        List<String> routes = new ArrayList<>();
        if (grid[0][0] != 1) return routes;
        boolean[][] seen = new boolean[n][n];
        seen[0][0] = true;
        walk(0, 0, n, grid, seen, new StringBuilder(), routes);
        return routes;
    }
}
