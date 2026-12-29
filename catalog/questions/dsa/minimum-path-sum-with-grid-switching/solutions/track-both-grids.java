import java.util.Arrays;

class Solution {
    public int minSwitchingPathSum(int[][] grid1, int[][] grid2, int switch_cost) {
        int rows = grid1.length, cols = grid1[0].length;
        final int INF = 1_000_000_000;  // more than any path can cost
        // The cheapest totals for the row above, standing in grid 1 and in grid 2.
        int[] above1 = new int[cols], above2 = new int[cols];
        Arrays.fill(above1, INF);
        Arrays.fill(above2, INF);
        for (int r = 0; r < rows; r++) {
            int[] best1 = new int[cols], best2 = new int[cols];
            for (int c = 0; c < cols; c++) {
                int arrive1, arrive2;
                if (r == 0 && c == 0) {
                    arrive1 = grid1[0][0];  // the path starts in grid 1
                    arrive2 = INF;
                } else {
                    int up1 = above1[c], up2 = above2[c];
                    int left1 = c > 0 ? best1[c - 1] : INF;
                    int left2 = c > 0 ? best2[c - 1] : INF;
                    int before1 = Math.min(up1, left1);
                    int before2 = Math.min(up2, left2);
                    arrive1 = before1 + grid1[r][c];
                    arrive2 = before2 + grid2[r][c];
                }
                // Switching on this cell costs switch_cost and charges nothing more.
                int switch1 = arrive2 + switch_cost;
                int switch2 = arrive1 + switch_cost;
                best1[c] = Math.min(arrive1, switch1);
                best2[c] = Math.min(arrive2, switch2);
            }
            above1 = best1;
            above2 = best2;
        }
        return Math.min(above1[cols - 1], above2[cols - 1]);
    }
}
