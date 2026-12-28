class Solution {
    public int[][] regionAverages(int[][] image, int threshold) {
        int m = image.length, n = image[0].length;
        // totals[r][c] adds up the levels of the smooth patches over a pixel, and counts[r][c] says how many there are.
        int[][] totals = new int[m][n], counts = new int[m][n];
        for (int i = 0; i + 2 < m; i++) {
            for (int j = 0; j + 2 < n; j++) {
                boolean smooth = isSmooth(image, threshold, i, j);
                if (!smooth) continue;
                int total = 0;
                for (int r = i; r < i + 3; r++) {
                    for (int c = j; c < j + 3; c++) total += image[r][c];
                }
                int level = total / 9;
                for (int r = i; r < i + 3; r++) {
                    for (int c = j; c < j + 3; c++) {
                        totals[r][c] += level;
                        counts[r][c] += 1;
                    }
                }
            }
        }
        // A pixel in no smooth patch has a count of 0 and keeps its own intensity.
        int[][] result = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) result[r][c] = counts[r][c] > 0 ? totals[r][c] / counts[r][c] : image[r][c];
        }
        return result;
    }

    // Compares all twelve neighbouring pairs of the patch whose top-left pixel is (i, j).
    private static boolean isSmooth(int[][] image, int threshold, int i, int j) {
        for (int r = i; r < i + 3; r++) {
            for (int c = j; c < j + 3; c++) {
                if (c + 1 < j + 3 && Math.abs(image[r][c] - image[r][c + 1]) > threshold) return false;
                if (r + 1 < i + 3 && Math.abs(image[r][c] - image[r + 1][c]) > threshold) return false;
            }
        }
        return true;
    }
}
