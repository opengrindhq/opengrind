class Solution {
    public int[][] floodFill(int[][] image, int sr, int sc, int color) {
        int old = image[sr][sc];
        if (old == color) return image;
        int m = image.length, n = image[0].length;
        image[sr][sc] = color;
        java.util.ArrayDeque<int[]> stack = new java.util.ArrayDeque<>();
        stack.push(new int[] {sr, sc});
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!stack.isEmpty()) {
            int[] cell = stack.pop();
            for (int[] step : steps) {
                int nr = cell[0] + step[0], nc = cell[1] + step[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && image[nr][nc] == old) {
                    image[nr][nc] = color;
                    stack.push(new int[] {nr, nc});
                }
            }
        }
        return image;
    }
}
