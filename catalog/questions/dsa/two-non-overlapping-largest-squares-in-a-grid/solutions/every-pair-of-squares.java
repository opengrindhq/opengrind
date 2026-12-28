import java.util.ArrayList;
import java.util.List;

class Solution {
    private static boolean usable(boolean[][] grid, int r, int c, int side) {
        for (int i = r; i < r + side; i++)
            for (int j = c; j < c + side; j++)
                if (!grid[i][j]) return false;
        return true;
    }

    public int largestSquarePair(boolean[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        for (int side = Math.min(rows, cols); side > 0; side--) {
            // Every usable square of this side, as the row and column of its top-left cell.
            List<int[]> squares = new ArrayList<>();
            for (int r = 0; r + side <= rows; r++)
                for (int c = 0; c + side <= cols; c++)
                    if (usable(grid, r, c, side)) squares.add(new int[]{r, c});
            for (int second = 0; second < squares.size(); second++) {
                for (int first = 0; first < second; first++) {
                    int rowGap = squares.get(second)[0] - squares.get(first)[0];
                    int colGap = Math.abs(squares.get(second)[1] - squares.get(first)[1]);
                    boolean apart = rowGap >= side || colGap >= side;
                    if (apart) return side;
                }
            }
        }
        return 0;
    }
}
