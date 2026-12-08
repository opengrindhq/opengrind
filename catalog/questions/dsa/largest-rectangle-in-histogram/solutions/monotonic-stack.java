class Solution {
    public int largestRectangleArea(int[] heights) {
        int n = heights.length;
        int best = 0;
        Deque<int[]> stack = new ArrayDeque<>(); // {start index, height}
        for (int i = 0; i <= n; i++) {
            int h = (i == n) ? 0 : heights[i];
            int start = i;
            while (!stack.isEmpty() && stack.peek()[1] >= h) {
                int[] top = stack.pop();
                best = Math.max(best, top[1] * (i - top[0]));
                start = top[0];
            }
            stack.push(new int[] {start, h});
        }
        return best;
    }
}
