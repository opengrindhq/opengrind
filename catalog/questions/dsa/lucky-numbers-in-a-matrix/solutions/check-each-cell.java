class Solution {
    public List<Integer> luckyNumbers(int[][] matrix) {
        int m = matrix.length, n = matrix[0].length;
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int value = matrix[i][j];
                int smallest = value, largest = value;
                for (int k = 0; k < n; k++) smallest = Math.min(smallest, matrix[i][k]);  // read the whole row
                for (int k = 0; k < m; k++) largest = Math.max(largest, matrix[k][j]);    // read the whole column
                if (value == smallest && value == largest) result.add(value);
            }
        }
        return result;
    }
}
