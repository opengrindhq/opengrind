class Solution {
    public int kthLargestValue(int[][] matrix, int k) {
        int n = matrix[0].length;
        int[] above = new int[n + 1];
        int[] values = new int[matrix.length * n];
        int at = 0;
        for (int[] row : matrix) {
            int[] here = new int[n + 1];
            for (int j = 1; j <= n; j++) {
                here[j] = above[j] ^ here[j - 1] ^ above[j - 1] ^ row[j - 1];
                values[at++] = here[j];
            }
            above = here;
        }
        Arrays.sort(values);
        return values[values.length - k];
    }
}
