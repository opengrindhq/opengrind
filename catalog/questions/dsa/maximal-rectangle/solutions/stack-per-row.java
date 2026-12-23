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
            Deque<Integer> stack = new ArrayDeque<>();  // columns still open; their heights rise from bottom to top
            for (int i = 0; i <= cols; i++) {
                int h = i < cols ? heights[i] : 0;  // past the last column, 0 closes the rest
                while (!stack.isEmpty() && heights[stack.peek()] >= h) {
                    int col = stack.pop();
                    int height = heights[col];
                    int left = stack.isEmpty() ? 0 : stack.peek() + 1;
                    int right = i - 1;
                    int width = right - left + 1;
                    int area = height * width;
                    best = Math.max(best, area);
                }
                stack.push(i);
            }
        }
        return best;
    }
}
