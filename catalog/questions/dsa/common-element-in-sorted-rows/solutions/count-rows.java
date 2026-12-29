class Solution {
    public int commonElement(int[][] matrix) {
        int rows = matrix.length;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int r = 0; r < rows; r++) {
            int[] row = matrix[r];
            Set<Integer> seen = new HashSet<>();
            for (int c = 0; c < row.length; c++) {
                int value = row[c];
                boolean repeat = seen.contains(value); // this row is already in the value's tally
                if (repeat) continue;
                seen.add(value);
                int tally = counts.getOrDefault(value, 0) + 1;
                counts.put(value, tally);
                if (tally == rows) return value;
            }
        }
        return -1;
    }
}
