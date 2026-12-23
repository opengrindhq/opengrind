class Solution {
    public int largestRectangleArea(int[] heights) {
        int n = heights.length;
        int best = 0;
        for (int start = 0; start < n; start++) {
            int shortest = heights[start];
            for (int end = start; end < n; end++) {
                shortest = Math.min(shortest, heights[end]);
                int width = end - start + 1;
                int area = shortest * width;
                best = Math.max(best, area);
            }
        }
        return best;
    }
}
