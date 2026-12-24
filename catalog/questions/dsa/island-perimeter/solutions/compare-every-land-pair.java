import java.util.ArrayList;
import java.util.List;

class Solution {
    public int islandPerimeter(int[][] grid) {
        List<int[]> cells = new ArrayList<>();
        for (int r = 0; r < grid.length; r++) {
            for (int c = 0; c < grid[0].length; c++) {
                if (grid[r][c] == 1) cells.add(new int[] {r, c});
            }
        }
        int touching = 0;
        for (int i = 0; i + 1 < cells.size(); i++) {
            for (int j = i + 1; j < cells.size(); j++) {
                int r1 = cells.get(i)[0], c1 = cells.get(i)[1];
                int r2 = cells.get(j)[0], c2 = cells.get(j)[1];
                if (Math.abs(r1 - r2) + Math.abs(c1 - c2) == 1) touching++;
            }
        }
        // Each touching pair hides two sides from the outline.
        return 4 * cells.size() - 2 * touching;
    }
}
