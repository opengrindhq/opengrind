class Solution {
    public List<Integer> luckyNumbers(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        // One number for each row: its smallest value.
        int[] rowMin = new int[m];
        for (int i = 0; i < m; i++) {
            int smallest = matrix[i][0];
            for (int j = 1; j < n; j++) smallest = Math.min(smallest, matrix[i][j]);
            rowMin[i] = smallest;
        }
        // One number for each column: its largest value.
        int[] colMax = new int[n];
        for (int j = 0; j < n; j++) {
            int largest = matrix[0][j];
            for (int i = 1; i < m; i++) largest = Math.max(largest, matrix[i][j]);
            colMax[j] = largest;
        }
        // A cell is lucky when it is both of its two numbers.
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int value = matrix[i][j];
                int rowLow = rowMin[i], colHigh = colMax[j];
                if (value == rowLow && value == colHigh) result.add(value);
            }
        }
        return result;
    }
}
