import java.util.*;

class Solution {
    public boolean isToeplitzMatrix(int[][] matrix) {
        // Column minus row is the same for every cell on one diagonal, so it names the diagonal.
        Map<Integer, List<Integer>> diagonals = new LinkedHashMap<>();
        for (int i = 0; i < matrix.length; i++) {
            for (int j = 0; j < matrix[i].length; j++) {
                diagonals.computeIfAbsent(j - i, d -> new ArrayList<>()).add(matrix[i][j]);
            }
        }
        for (List<Integer> values : diagonals.values()) {
            for (int a : values) {
                for (int b : values) {
                    if (a != b) {
                        return false;
                    }
                }
            }
        }
        return true;
    }
}
