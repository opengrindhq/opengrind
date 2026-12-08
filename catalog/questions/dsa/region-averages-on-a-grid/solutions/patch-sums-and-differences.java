class Solution {
    public int[][] regionAverages(int[][] image, int threshold) {
        int m = image.length, n = image[0].length;
        // badH[r][c]: (r, c) and (r, c + 1) differ by more than the threshold.
        // badV[r][c]: (r, c) and (r + 1, c) differ by more than the threshold.
        boolean[][] badH = new boolean[m][n], badV = new boolean[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                badH[r][c] = c + 1 < n && Math.abs(image[r][c] - image[r][c + 1]) > threshold;
                badV[r][c] = r + 1 < m && Math.abs(image[r][c] - image[r + 1][c]) > threshold;
            }
        }
        // colOk[i][j]: the horizontal pairs in column j, rows i..i+2, are all within the threshold.
        // rowOk[i][j]: the vertical pairs in row i, columns j..j+2, are all within the threshold.
        boolean[][] colOk = new boolean[m][n], rowOk = new boolean[m][n];
        for (int i = 0; i + 2 < m; i++) {
            for (int j = 0; j < n; j++) colOk[i][j] = !(badH[i][j] || badH[i + 1][j] || badH[i + 2][j]);
        }
        for (int i = 0; i < m; i++) {
            for (int j = 0; j + 2 < n; j++) rowOk[i][j] = !(badV[i][j] || badV[i][j + 1] || badV[i][j + 2]);
        }
        // Prefix sums of the image give any patch's total in constant time.
        long[][] pre = new long[m + 1][n + 1];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                pre[r + 1][c + 1] = pre[r][c + 1] + pre[r + 1][c] - pre[r][c] + image[r][c];
            }
        }
        // Difference arrays: adding a value to a whole 3 x 3 patch takes four corner updates.
        long[][] addSum = new long[m + 1][n + 1], addCnt = new long[m + 1][n + 1];
        for (int i = 0; i + 2 < m; i++) {
            for (int j = 0; j + 2 < n; j++) {
                if (!(colOk[i][j] && colOk[i][j + 1] && rowOk[i][j] && rowOk[i + 1][j])) continue;
                long total = pre[i + 3][j + 3] - pre[i][j + 3] - pre[i + 3][j] + pre[i][j];
                addPatch(addSum, i, j, total / 9);
                addPatch(addCnt, i, j, 1);
            }
        }
        // Two running sums turn the corner updates into the total and the count for each pixel.
        int[][] result = new int[m][n];
        long[] runSum = new long[n], runCnt = new long[n];
        for (int r = 0; r < m; r++) {
            long rowSum = 0, rowCnt = 0;
            for (int c = 0; c < n; c++) {
                rowSum += addSum[r][c];
                rowCnt += addCnt[r][c];
                runSum[c] += rowSum;
                runCnt[c] += rowCnt;
                result[r][c] = runCnt[c] > 0 ? (int) (runSum[c] / runCnt[c]) : image[r][c];
            }
        }
        return result;
    }

    private static void addPatch(long[][] d, int i, int j, long v) {
        d[i][j] += v;
        d[i][j + 3] -= v;
        d[i + 3][j] -= v;
        d[i + 3][j + 3] += v;
    }
}
