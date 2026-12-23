import java.util.*;

class Solution {
    public int[][] floodFill(int[][] image, int sr, int sc, int color) {
        int old = image[sr][sc];
        if (old == color) return image;
        int m = image.length, n = image[0].length;
        image[sr][sc] = color;
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[] {sr, sc});
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!stack.isEmpty()) {
            int[] cell = stack.pop();
            int r = cell[0], c = cell[1];
            // A cell on one of its four sides that still has the old colour joins the region.
            List<int[]> joined = new ArrayList<>();
            for (int[] step : steps) {
                int nr = r + step[0], nc = c + step[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && image[nr][nc] == old) {
                    joined.add(new int[] {nr, nc});
                }
            }
            for (int[] next : joined) {
                image[next[0]][next[1]] = color;
                stack.push(next);
            }
        }
        return image;
    }
}
