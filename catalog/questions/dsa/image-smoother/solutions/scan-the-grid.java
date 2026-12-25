import java.util.*;

class Solution {
    public int[][] imageSmoother(int[][] img) {
        int rows = img.length;
        int cols = img[0].length;
        int[][] out = new int[rows][cols];
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                List<int[]> block = new ArrayList<>();
                for (int rr = 0; rr < rows; rr++) {
                    for (int cc = 0; cc < cols; cc++) {
                        if (Math.abs(rr - r) <= 1 && Math.abs(cc - c) <= 1) {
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
