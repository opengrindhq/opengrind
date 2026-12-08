class Solution {
    public int[][] modifiedMatrix(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        int[] colMax = new int[n];
        Arrays.fill(colMax, -1);
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                colMax[j] = Math.max(colMax[j], matrix[i][j]);
            }
        }
        int[][] answer = new int[m][n];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                answer[i][j] = matrix[i][j] == -1 ? colMax[j] : matrix[i][j];
            }
        }
        return answer;
    }
}
