import java.util.ArrayList;
import java.util.List;

class Solution {
    private int[] parent;

    public int swimInWater(int[][] grid) {
        int n = grid.length;
        int[] where = new int[n * n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                where[grid[r][c]] = r * n + c;
            }
        }
        parent = new int[n * n];
        for (int i = 0; i < n * n; i++) {
            parent[i] = i;
        }
        boolean[] opened = new boolean[n * n];
        int goal = n * n - 1;
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int t = 0; t < n * n; t++) {
            int cell = where[t];
            int r = cell / n, c = cell % n;
            opened[cell] = true;
            List<Integer> joined = new ArrayList<>(); // heights of the open neighbours this cell links to
            for (int[] s : steps) {
                int nr = r + s[0], nc = c + s[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && opened[nr * n + nc]) {
                    parent[find(cell)] = find(nr * n + nc);
                    joined.add(grid[nr][nc]);
                }
            }
            int startGroup = find(0), finishGroup = find(goal);
            if (startGroup == finishGroup) {
                return t;
            }
        }
        return -1;
    }

    private int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
