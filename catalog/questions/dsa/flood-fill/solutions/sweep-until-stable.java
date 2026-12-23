import java.util.*;

class Solution {
    public int[][] floodFill(int[][] image, int sr, int sc, int color) {
        int old = image[sr][sc];
        if (old == color) return image;
        int m = image.length, n = image[0].length;
        boolean[][] inside = new boolean[m][n];
        inside[sr][sc] = true;
        boolean changed = true;
        while (changed) {
            List<int[]> joined = new ArrayList<>();  // The cells this scan adds to the region.
            for (int r = 0; r < m; r++) {
                for (int c = 0; c < n; c++) {
                    if (inside[r][c] || image[r][c] != old) continue;
                    if ((r > 0 && inside[r - 1][c]) || (r + 1 < m && inside[r + 1][c])
                            || (c > 0 && inside[r][c - 1]) || (c + 1 < n && inside[r][c + 1])) {
                        inside[r][c] = true;
                        joined.add(new int[] {r, c});
                    }
                }
            }
            changed = joined.size() > 0;
        }
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (inside[r][c]) image[r][c] = color;
            }
        }
        return image;
    }
}
