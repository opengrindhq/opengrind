import java.util.*;

class Solution {
    public int countAdjacentOnes(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        List<int[]> zeros = new ArrayList<>(), ones = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 0) zeros.add(new int[]{r, c});
                else ones.add(new int[]{r, c});
            }
        }
        int total = 0;
        for (int i = 0; i < zeros.size(); i++) {
            for (int j = 0; j < ones.size(); j++) {
                int r1 = zeros.get(i)[0], c1 = zeros.get(i)[1];
                int r2 = ones.get(j)[0], c2 = ones.get(j)[1];
                int down = Math.abs(r1 - r2);
                int across = Math.abs(c1 - c2);
                int gap = down + across;
                if (gap == 1) total++;
            }
        }
        return total;
    }
}
