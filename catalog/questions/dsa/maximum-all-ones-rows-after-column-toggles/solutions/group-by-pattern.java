class Solution {
    public int maxFullRows(int[][] matrix, int k) {
        Map<String, Integer> counts = new HashMap<>();
        Map<String, Integer> zerosOf = new HashMap<>();
        for (int[] row : matrix) {
            String key = Arrays.toString(row);
            counts.merge(key, 1, Integer::sum);
            int zeros = 0;
            for (int cell : row) {
                if (cell == 0) zeros++;
            }
            zerosOf.put(key, zeros);
        }
        int best = 0;
        for (String pattern : counts.keySet()) {
            int copies = counts.get(pattern);
            int leftover = k - zerosOf.get(pattern);
            int odd = leftover % 2;
            // Spare toggles cancel only in pairs, two on the same column.
            if (leftover >= 0 && odd == 0) {
                best = Math.max(best, copies);
            }
        }
        return best;
    }
}
