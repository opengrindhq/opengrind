class Solution {
    public int numSubmat(int[][] mat) {
        int width = mat[0].length;
        int[] heights = new int[width];
        int total = 0;
        for (int[] row : mat) {
            for (int j = 0; j < width; j++) heights[j] = row[j] == 1 ? heights[j] + 1 : 0;
            int[] ways = new int[width];
            Deque<Integer> stack = new ArrayDeque<>();
            for (int j = 0; j < width; j++) {
                while (!stack.isEmpty() && heights[stack.peek()] >= heights[j]) stack.pop();
                int prev = stack.isEmpty() ? -1 : stack.peek();
                ways[j] = (prev >= 0 ? ways[prev] : 0) + heights[j] * (j - prev);
                stack.push(j);
                total += ways[j];
            }
        }
        return total;
    }
}
