class Solution {
    public int largestSubmatrix(int[][] matrix) {
        int n = matrix[0].length;
        // heights[j]: how many 1s stack up in column j, ending at the current row.
        int[] heights = new int[n];
        int best = 0;
        for (int[] row : matrix) {
            for (int j = 0; j < n; j++) heights[j] = row[j] == 1 ? heights[j] + 1 : 0;
            int[] sorted = heights.clone();
            Arrays.sort(sorted);
            for (int rank = 1; rank <= n; rank++) {
                int h = sorted[n - rank];
                best = Math.max(best, h * rank);
            }
        }
        return best;
    }
}
