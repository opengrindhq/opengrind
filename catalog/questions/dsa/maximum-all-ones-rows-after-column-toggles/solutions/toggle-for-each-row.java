class Solution {
    public int maxFullRows(int[][] matrix, int k) {
        int best = 0;
        for (int[] row : matrix) {
            // To fill this row, toggle each column where it holds a 0.
            List<Integer> columns = new ArrayList<>();
            for (int c = 0; c < row.length; c++) {
                if (row[c] == 0) columns.add(c);
            }
            int[][] after = new int[matrix.length][];
            int full = 0;
            for (int r = 0; r < matrix.length; r++) {
                int[] other = matrix[r].clone();
                for (int c : columns) other[c] = 1 - other[c];
                after[r] = other;
                boolean allOnes = true;
                for (int cell : other) {
                    if (cell == 0) allOnes = false;
                }
                if (allOnes) full++;
            }
            int leftover = k - columns.size();
            int odd = leftover % 2;
            // Spare toggles cancel only in pairs, two on the same column.
            if (leftover >= 0 && odd == 0) {
                best = Math.max(best, full);
            }
        }
        return best;
    }
}
