class Solution {
    public int numSubmatrixSumTarget(int[][] matrix, int target) {
        int rows = matrix.length, cols = matrix[0].length;
        long count = 0;
        for (int top = 0; top < rows; top++) {
            long[] columnSums = new long[cols];
            for (int bottom = top; bottom < rows; bottom++) {
                for (int c = 0; c < cols; c++) columnSums[c] += matrix[bottom][c];
                HashMap<Long, Long> seen = new HashMap<>();
                seen.put(0L, 1L);  // running total -> times it came up; 0 is the empty start
                long running = 0;
                for (int right = 0; right < cols; right++) {
                    running += columnSums[right];
                    long need = running - target;
                    long found = seen.getOrDefault(need, 0L);
                    count += found;
                    seen.merge(running, 1L, Long::sum);
                }
            }
        }
        return (int) count;
    }
}
