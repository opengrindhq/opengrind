class Solution {
    public int calculateMinimumHP(int[][] dungeon) {
        int rows = dungeon.length, cols = dungeon[0].length;
        // need[i][j]: least health on arriving at room (i, j) that still gets the hero to the end alive
        int[][] need = new int[rows + 1][cols + 1];
        for (int[] row : need) {
            Arrays.fill(row, Integer.MAX_VALUE);
        }
        for (int i = rows - 1; i >= 0; i--) {
            for (int j = cols - 1; j >= 0; j--) {
                int down = need[i + 1][j], right = need[i][j + 1];
                // the last room: only stay alive
                int leave = (i == rows - 1 && j == cols - 1) ? 1 : Math.min(down, right);
                int before = leave - dungeon[i][j];  // undo what this room does
                need[i][j] = Math.max(1, before);
            }
        }
        return need[0][0];
    }
}
