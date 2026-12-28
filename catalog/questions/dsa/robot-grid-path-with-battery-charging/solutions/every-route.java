class Solution {
    public int[] minCostRoute(char[][] grid) {
        List<int[]> path = new ArrayList<>();
        for (int r = 0; r < grid.length; r++) {
            for (int c = 0; c < grid[0].length; c++) {
                if (grid[r][c] == 'S') path.add(new int[]{r, c});
            }
        }
        List<List<int[]>> routes = new ArrayList<>();
        allRoutes(grid, path, routes);
        int[] best = null;
        for (List<int[]> route : routes) {
            int charges = 0;
            for (int[] cell : route) {
                if (grid[cell[0]][cell[1]] == 'C') charges++;
            }
            int moves = route.size() - 1;
            int battery = moves - charges; // every move uses one charge or one battery
            int[] cost = {charges, battery, moves};
            if (best == null || compareCost(cost, best) < 0) best = cost;
        }
        return best;
    }

    // Adds every way to carry path on to the destination without entering a cell twice.
    private void allRoutes(char[][] grid, List<int[]> path, List<List<int[]>> routes) {
        int r = path.get(path.size() - 1)[0], c = path.get(path.size() - 1)[1];
        if (grid[r][c] == 'T') {
            routes.add(new ArrayList<>(path));
            return;
        }
        int[] dr = {0, 1, 0, -1};
        int[] dc = {1, 0, -1, 0};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= grid.length || nc < 0 || nc >= grid[0].length) continue;
            boolean entered = false;
            for (int[] cell : path) {
                if (cell[0] == nr && cell[1] == nc) entered = true;
            }
            if (entered) continue;
            path.add(new int[]{nr, nc});
            allRoutes(grid, path, routes);
            path.remove(path.size() - 1);
        }
    }

    // Compares left to right, so the first number that differs decides.
    private static int compareCost(int[] a, int[] b) {
        for (int i = 0; i < 3; i++) {
            if (a[i] != b[i]) return Integer.compare(a[i], b[i]);
        }
        return 0;
    }
}
