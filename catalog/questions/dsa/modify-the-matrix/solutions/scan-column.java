class Solution {
    public int[][] modifiedMatrix(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        int[][] answer = new int[m][];
        for (int i = 0; i < m; i++) {
            answer[i] = matrix[i].clone();
            for (int j = 0; j < n; j++) {
                if (matrix[i][j] == -1) {
                    // Read the whole column to find its largest value.
                    int largest = -1;
                    for (int r = 0; r < m; r++) {
                        largest = Math.max(largest, matrix[r][j]);
                    }
                    answer[i][j] = largest;
                }
            }
        }
        return answer;
    }
}
