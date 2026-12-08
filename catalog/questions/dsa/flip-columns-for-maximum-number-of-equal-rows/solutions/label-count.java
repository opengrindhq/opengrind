import java.util.*;

class Solution {
    public int maxEqualRowsAfterFlips(int[][] matrix) {
        Map<List<Integer>, Integer> counts = new HashMap<>();
        int best = 0;
        for (int[] row : matrix) {
            List<Integer> label = new ArrayList<>();
            for (int cell : row) label.add(cell ^ row[0]);
            int count = counts.merge(label, 1, Integer::sum);
            best = Math.max(best, count);
        }
        return best;
    }
}
