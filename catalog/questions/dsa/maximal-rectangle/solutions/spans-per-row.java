class Solution {
    public int maximalRectangle(char[][] matrix) {
        int rows = matrix.length;
        int cols = matrix[0].length;
        int[] heights = new int[cols];
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                heights[c] = matrix[r][c] == '1' ? heights[c] + 1 : 0;
            }
            for (int left = 0; left < cols; left++) {
                int low = heights[left];
                for (int right = left; right < cols; right++) {
                    low = Math.min(low, heights[right]);  // the shortest column caps the run
                    int width = right - left + 1;
                    int area = low * width;
                    best = Math.max(best, area);
                }
            }
        }
        return best;
    }
}
