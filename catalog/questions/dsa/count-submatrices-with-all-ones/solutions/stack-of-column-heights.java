class Solution {
    public int numSubmat(int[][] mat) {
        int width = mat[0].length;
        int[] heights = new int[width];
        int total = 0;
        for (int[] row : mat) {
            for (int col = 0; col < width; col++) heights[col] = row[col] == 1 ? heights[col] + 1 : 0;
            // ways[j]: all-ones rectangles with their bottom edge on this row and their right edge at column j.
            int[] ways = new int[width];
            Deque<Integer> stack = new ArrayDeque<>();
            for (int j = 0; j < width; j++) {
                int height = heights[j];
                while (!stack.isEmpty() && heights[stack.peek()] >= height) stack.pop();
                int prev = stack.isEmpty() ? -1 : stack.peek();  // the nearest shorter column on the left
                int carried = prev >= 0 ? ways[prev] : 0;  // rectangles that reach back over prev
                int wide = j - prev;
                int fresh = height * wide;  // rectangles that start after prev
                ways[j] = carried + fresh;
                stack.push(j);
                total += ways[j];
            }
        }
        return total;
    }
}
