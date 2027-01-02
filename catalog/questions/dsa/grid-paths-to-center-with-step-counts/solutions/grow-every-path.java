import java.util.*;

class Solution {
    public int countCenterPaths(int[][] grid) {
        int n = grid.length, mid = n / 2;
        int[][] corners = {{0, 0}, {0, n - 1}, {n - 1, 0}, {n - 1, n - 1}};
        List<List<List<Integer>>> paths = new ArrayList<>();
        for (int[] corner : corners) {
            paths.add(List.of(List.of(corner[0], corner[1])));
        }
        int total = 0;
        while (!paths.isEmpty()) {
            List<List<List<Integer>>> longer = new ArrayList<>();
            for (List<List<Integer>> path : paths) {
                List<Integer> last = path.get(path.size() - 1);
                int r = last.get(0), c = last.get(1);
                if (r == mid && c == mid) {
                    total++;
                    continue;
                }
                int power = grid[r][c];
                if (power == 0) continue;
                int[][] landings = {{r + power, c}, {r - power, c}, {r, c + power}, {r, c - power}};
                for (int[] landing : landings) {
                    int nr = landing[0], nc = landing[1];
                    if (nr < 0 || nr >= n || nc < 0 || nc >= n) continue;
                    List<Integer> next = List.of(nr, nc);
                    if (path.contains(next)) continue;
                    List<List<Integer>> copy = new ArrayList<>(path);
                    copy.add(next);
                    longer.add(copy);
                }
            }
            paths = longer;
        }
        return total;
    }
}
