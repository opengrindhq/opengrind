class Solution {
    public int kthLargestValue(int[][] matrix, int k) {
        int n = matrix[0].length;
        int[] above = new int[n + 1];
        int[] values = new int[matrix.length * n];
        int at = 0;
        for (int[] row : matrix) {
            int[] here = new int[n + 1];
            for (int j = 1; j <= n; j++) {
                int up = above[j];
                int left = here[j - 1];
                int shared = above[j - 1]; // the block inside both rectangles
                int cell = row[j - 1];
                // up ^ left cancels the shared block, so XOR it back in once.
                here[j] = up ^ left ^ shared ^ cell;
                values[at++] = here[j];
            }
            above = here;
        }
        Arrays.sort(values);
        return values[values.length - k];
    }
}
