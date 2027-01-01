class Solution {
    public int minimumArea(int[][] grid) {
        int top = Integer.MAX_VALUE, bottom = -1, left = Integer.MAX_VALUE, right = -1;
        int area = 0;
        for (int i = 0; i < grid.length; i++) {
            for (int j = 0; j < grid[i].length; j++) {
                if (grid[i][j] == 1) {
                    top = Math.min(top, i);
                    bottom = Math.max(bottom, i);
                    left = Math.min(left, j);
                    right = Math.max(right, j);
                    int height = bottom - top + 1;
                    int width = right - left + 1;
                    area = height * width; // the smallest rectangle around the ones so far
                }
            }
        }
        return area;
    }
}
