class Solution {
    public int largestRectangleArea(int[] heights) {
        int n = heights.length;
        int best = 0;
        Deque<int[]> stack = new ArrayDeque<>(); // {start, height} of rectangles still open; heights rise from bottom to top
        for (int i = 0; i <= n; i++) {
            int h = (i == n) ? 0 : heights[i]; // the extra zero-height bar empties the stack
            int start = i;
            while (!stack.isEmpty() && stack.peek()[1] >= h) {
                int[] top = stack.pop();
                start = top[0];
                int height = top[1];
                int width = i - start;
                int area = height * width;
                best = Math.max(best, area);
            }
            stack.push(new int[] {start, h}); // h fits as far back as the last rectangle it closed
        }
        return best;
    }
}
