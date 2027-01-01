import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] countIsolatedLetters(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        String[] letters = {"101111101", "111010111", "111010010"};
        int[][] border = {{-1,0},{-1,1},{-1,2},{3,0},{3,1},{3,2},{0,-1},{1,-1},{2,-1},{0,3},{1,3},{2,3}};
        int[] counts = new int[3];
        for (int k = 0; k < 3; k++) {
            List<int[]> found = new ArrayList<>();  // top-left corners of every block that is letter k
            for (int r = 0; r + 3 <= m; r++) {
                for (int c = 0; c + 3 <= n; c++) {
                    StringBuilder sb = new StringBuilder();
                    for (int dr = 0; dr < 3; dr++)
                        for (int dc = 0; dc < 3; dc++)
                            sb.append(grid[r + dr][c + dc]);
                    String key = sb.toString();
                    if (key.equals(letters[k])) found.add(new int[]{r, c});
                }
            }
            for (int[] corner : found) {
                int r = corner[0], c = corner[1];
                List<int[]> touching = new ArrayList<>();  // the 1s beside the block, at most 12
                for (int[] d : border) {
                    int x = r + d[0], y = c + d[1];
                    if (x >= 0 && x < m && y >= 0 && y < n && grid[x][y] == 1) touching.add(new int[]{x, y});
                }
                if (touching.isEmpty()) counts[k]++;
            }
        }
        return counts;
    }
}
