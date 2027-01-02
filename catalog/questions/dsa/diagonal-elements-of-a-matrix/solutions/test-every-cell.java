import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] diagonalElements(int[][] grid) {
        int rows = grid.length;
        int cols = grid[0].length;
        List<Integer> out = new ArrayList<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (r == c) out.add(grid[r][c]);
            }
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
