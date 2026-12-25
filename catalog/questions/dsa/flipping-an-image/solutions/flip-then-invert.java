class Solution {
    public int[][] flipAndInvertImage(int[][] image) {
        int n = image.length;
        int[][] result = new int[n][];
        for (int r = 0; r < n; r++) {
            int[] row = image[r];
            int[] flipped = new int[n];
            for (int col = 0; col < n; col++) {
                flipped[col] = row[n - 1 - col];
            }
            int[] inverted = new int[n];
            for (int col = 0; col < n; col++) {
                inverted[col] = 1 - flipped[col];
            }
            result[r] = inverted;
        }
        return result;
    }
}
