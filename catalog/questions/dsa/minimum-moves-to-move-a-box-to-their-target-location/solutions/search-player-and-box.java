class Solution {
    private char[][] grid;

    private boolean isOpen(int r, int c) {
        return r >= 0 && r < grid.length && c >= 0 && c < grid[0].length && grid[r][c] != '#';
    }

    public int minPushBox(char[][] grid) {
        this.grid = grid;
        int rows = grid.length, cols = grid[0].length;
        int[] start = null, box = null, target = null;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'S') start = new int[] {r, c};
                else if (grid[r][c] == 'B') box = new int[] {r, c};
                else if (grid[r][c] == 'T') target = new int[] {r, c};
            }
        // fewest[boxR][boxC][r][c]: the pushes made when the box and the player first stand on those two cells, or -1.
        int[][][][] fewest = new int[rows][cols][rows][cols];
        for (int[][][] a : fewest)
            for (int[][] b : a)
                for (int[] row : b) Arrays.fill(row, -1);
        int[] dr = {-1, 1, 0, 0}, dc = {0, 0, -1, 1};
        // A state is the box's cell and the player's cell. Walking keeps the level, a push starts the next one.
        List<int[]> level = new ArrayList<>();
        level.add(new int[] {box[0], box[1], start[0], start[1]});
        int pushes = 0;
        while (!level.isEmpty()) {
            List<int[]> upcoming = new ArrayList<>();
            for (int i = 0; i < level.size(); i++) {   // level grows as the player walks
                int[] state = level.get(i);
                int boxR = state[0], boxC = state[1], r = state[2], c = state[3];
                if (fewest[boxR][boxC][r][c] >= 0) continue;
                fewest[boxR][boxC][r][c] = pushes;
                if (boxR == target[0] && boxC == target[1]) return pushes;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (isOpen(nr, nc) && !(nr == boxR && nc == boxC) && fewest[boxR][boxC][nr][nc] < 0)
                        level.add(new int[] {boxR, boxC, nr, nc});
                }
                if (Math.abs(boxR - r) + Math.abs(boxC - c) == 1) {   // the player can step into the box
                    int slideR = 2 * boxR - r, slideC = 2 * boxC - c;   // the cell on the far side of the box
                    if (isOpen(slideR, slideC)) upcoming.add(new int[] {slideR, slideC, boxR, boxC});
                }
            }
            level = upcoming;
            pushes++;
        }
        return -1;
    }
}
