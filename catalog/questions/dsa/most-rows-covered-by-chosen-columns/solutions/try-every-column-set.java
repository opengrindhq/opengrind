class Solution {
    public int maxCoveredRows(int[][] matrix, int numSelect) {
        int cols = matrix[0].length;
        int[] rowMasks = new int[matrix.length];
        for (int i = 0; i < matrix.length; i++) {
            for (int j = 0; j < cols; j++) {
                if (matrix[i][j] == 1) rowMasks[i] |= 1 << j;
            }
        }
        int best = 0;
        for (int chosen = 0; chosen < (1 << cols); chosen++) {
            if (Integer.bitCount(chosen) != numSelect) continue;
            int covered = 0;
            for (int mask : rowMasks) {
                if ((mask & ~chosen) == 0) covered++;
            }
            best = Math.max(best, covered);
        }
        return best;
    }
}
