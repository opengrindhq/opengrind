class Solution {
    public int[][] modifiedMatrix(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        // First pass: the largest value in each column. No cell is below -1.
        int[] colMax = new int[n];
        Arrays.fill(colMax, -1);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                colMax[j] = Math.max(colMax[j], matrix[i][j]);
            }
        }
        // Second pass: each -1 takes its column's largest value.
        int[][] answer = new int[m][];
        for (int i = 0; i < m; i++) {
            answer[i] = matrix[i].clone();
            for (int j = 0; j < n; j++) {
                int value = matrix[i][j];
                if (value == -1) {
                    answer[i][j] = colMax[j];
                }
            }
        }
        return answer;
    }
}
