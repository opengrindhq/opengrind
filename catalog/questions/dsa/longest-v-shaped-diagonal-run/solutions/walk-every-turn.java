import java.util.ArrayList;
import java.util.List;

class Solution {
    // Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
    private static final int[] DI = {1, 1, -1, -1};
    private static final int[] DJ = {1, -1, -1, 1};
    // AFTER[v] is the value that must come right after v on a run.
    private static final int[] AFTER = {2, 2, 0};

    public int lenOfVDiagonal(int[][] grid) {
        int best = 0;
        for (int i = 0; i < grid.length; i++) {
            for (int j = 0; j < grid[0].length; j++) {
                if (grid[i][j] != 1) continue;
                for (int k = 0; k < 4; k++) {
                    int k2 = (k + 1) % 4;
                    List<int[]> first = walk(grid, i, j, k);
                    // Turn after 1 cell, after 2 cells, and so on, up to the end of the first leg.
                    for (int size = 1; size <= first.size(); size++) {
                        int row = first.get(size - 1)[0], col = first.get(size - 1)[1];
                        int after = walk(grid, row, col, k2).size() - 1;
                        int total = size + after;
                        best = Math.max(best, total);
                    }
                }
            }
        }
        return best;
    }

    // The cells of one leg: from (r, c) in one direction, for as long as the pattern holds.
    private static List<int[]> walk(int[][] grid, int r, int c, int way) {
        int n = grid.length, m = grid[0].length, dr = DI[way], dc = DJ[way];
        List<int[]> cells = new ArrayList<>();
        cells.add(new int[] {r, c});
        while (r + dr >= 0 && r + dr < n && c + dc >= 0 && c + dc < m && grid[r + dr][c + dc] == AFTER[grid[r][c]]) {
            r += dr;
            c += dc;
            cells.add(new int[] {r, c});
        }
        return cells;
    }
}
