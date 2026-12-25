import java.util.*;

class Solution {
    public int[][] imageSmoother(int[][] img) {
        int rows = img.length;
        int cols = img[0].length;
        int[][] out = new int[rows][cols];
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                List<int[]> block = new ArrayList<>();
                for (int dr = -1; dr <= 1; dr++) {
                    for (int dc = -1; dc <= 1; dc++) {
                        int rr = r + dr;
                        int cc = c + dc;
                        if (rr >= 0 && rr < rows && cc >= 0 && cc < cols) {
                            block.add(new int[]{rr, cc});
                        }
                    }
                }
                int total = 0;
                for (int[] at : block) total += img[at[0]][at[1]];
                int count = block.size();
                out[r][c] = total / count;
            }
        }
        return out;
    }
}
