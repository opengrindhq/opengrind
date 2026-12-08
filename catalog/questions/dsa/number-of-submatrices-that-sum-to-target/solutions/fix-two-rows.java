class Solution {
    public int numSubmatrixSumTarget(int[][] matrix, int target) {
        int rows = matrix.length, cols = matrix[0].length;
        long count = 0;
        for (int top = 0; top < rows; top++) {
            long[] columnSums = new long[cols];
            for (int bottom = top; bottom < rows; bottom++) {
                for (int c = 0; c < cols; c++) columnSums[c] += matrix[bottom][c];
                HashMap<Long, Long> seen = new HashMap<>();
                seen.put(0L, 1L);
                long running = 0;
                for (long total : columnSums) {
                    running += total;
                    count += seen.getOrDefault(running - target, 0L);
                    seen.merge(running, 1L, Long::sum);
                }
            }
        }
        return (int) count;
    }
}
