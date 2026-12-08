class Solution {
    public int[] findBall(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[] answer = new int[cols];
        for (int start = 0; start < cols; start++) {
            int col = start;
            for (int row = 0; row < rows; row++) {
                int step = grid[row][col];
                int nxt = col + step;
                // Stuck: the ball would leave past a side wall, or the mirror it enters sends it straight back.
                if (nxt < 0 || nxt >= cols || grid[row][nxt] != step) {
                    col = -1;
                    break;
                }
                col = nxt;
            }
            answer[start] = col;
        }
        return answer;
    }
}
