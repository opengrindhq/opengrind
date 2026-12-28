class Solution {
    public int largestSubmatrix(int[][] matrix) {
        int rows = matrix.length;
        int cols = matrix[0].length;
        int[] heights = new int[cols];  // how many 1s stand in each column, straight up from the current row
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                heights[c] = matrix[r][c] == 1 ? heights[c] + 1 : 0;
            }
            int[] tallest = heights.clone();  // a copy, so each height stays with its column
            Arrays.sort(tallest);  // shortest first, so the tallest columns are read from the end
            for (int width = 1; width <= cols; width++) {
                int height = tallest[cols - width];  // the shortest of the `width` tallest columns
                int area = height * width;
                best = Math.max(best, area);
            }
        }
        return best;
    }
}
