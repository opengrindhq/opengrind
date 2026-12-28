import java.util.ArrayList;
import java.util.List;

class Solution {
    public long countRightTriangles(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        long total = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0) continue;
                List<Integer> rowPartners = new ArrayList<>(), colPartners = new ArrayList<>();
                for (int i = 0; i < n; i++) if (i != c && grid[r][i] == 1) rowPartners.add(i);
                for (int i = 0; i < m; i++) if (i != r && grid[i][c] == 1) colPartners.add(i);
                long found = 0; // triangles with their right angle at this cell
                for (int side : rowPartners) {
                    for (int end : colPartners) found++;
                }
                total += found;
            }
        }
        return total;
    }
}
