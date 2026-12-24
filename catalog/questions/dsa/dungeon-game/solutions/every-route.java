class Solution {
    private int best;

    public int calculateMinimumHP(int[][] dungeon) {
        best = Integer.MAX_VALUE;
        walk(dungeon, 0, 0, 0, Integer.MAX_VALUE);
        return best;
    }

    // running: sum of the rooms before this one; lowest: the smallest that sum has been
    private void walk(int[][] dungeon, int i, int j, int running, int lowest) {
        int rows = dungeon.length, cols = dungeon[0].length;
        int total = running + dungeon[i][j];
        int low = Math.min(lowest, total);
        int start = Math.max(1, 1 - low);  // enough to have 1 left at the lowest point so far
        if (i == rows - 1 && j == cols - 1) {
            best = Math.min(best, start);
            return;
        }
        String move;
        if (i + 1 < rows) {
            move = "down";
            walk(dungeon, i + 1, j, total, low);
        }
        if (j + 1 < cols) {
            move = "right";
            walk(dungeon, i, j + 1, total, low);
        }
    }
}
