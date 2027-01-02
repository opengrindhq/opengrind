import java.util.ArrayList;
import java.util.List;

class Solution {
    public int longestSimplePath(int[][] grid, int sx, int sy, int dx, int dy) {
        if (grid[sx][sy] == 0 || grid[dx][dy] == 0) return -1;
        int[] best = {-1};
        List<List<Integer>> route = new ArrayList<>();
        route.add(List.of(sx, sy));
        walk(grid, route, dx, dy, best);
        return best[0];
    }

    // The route holds every cell used so far, and its last cell is where we stand.
    private void walk(int[][] grid, List<List<Integer>> route, int dx, int dy, int[] best) {
        List<Integer> here = route.get(route.size() - 1);
        int x = here.get(0), y = here.get(1);
        if (x == dx && y == dy) {
            int steps = route.size() - 1;
            best[0] = Math.max(best[0], steps);
            return;
        }
        int[] ddx = {-1, 1, 0, 0}, ddy = {0, 0, -1, 1};
        for (int k = 0; k < 4; k++) {
            int nx = x + ddx[k], ny = y + ddy[k];
            if (nx < 0 || nx >= grid.length || ny < 0 || ny >= grid[0].length || grid[nx][ny] == 0) continue;
            List<Integer> cell = List.of(nx, ny);
            if (route.contains(cell)) continue;
            List<List<Integer>> longer = new ArrayList<>(route);
            longer.add(cell);
            walk(grid, longer, dx, dy, best);
        }
    }
}
