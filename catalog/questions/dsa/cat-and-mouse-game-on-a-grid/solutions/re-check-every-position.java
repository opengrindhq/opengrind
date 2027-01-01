class Solution {
    private static final int MOUSE_TURN = 0, CAT_TURN = 1;

    // The cells where an animal on `start` can end its turn: the same cell, or 1 to `jump` cells along one line.
    private static List<Integer> reach(String[] grid, int start, int jump) {
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        int rows = grid.length, cols = grid[0].length();
        List<Integer> spots = new ArrayList<>();
        spots.add(start);
        for (int d = 0; d < 4; d++) {
            for (int step = 1; step <= jump; step++) {
                int r = start / cols + dr[d] * step, c = start % cols + dc[d] * step;
                if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r].charAt(c) == '#') break;
                spots.add(r * cols + c);
            }
        }
        return spots;
    }

    public boolean canMouseWin(String[] grid, int catJump, int mouseJump) {
        // The cell at row r, column c gets the number r * cols + c.
        int cols = grid[0].length(), cells = grid.length * cols;
        int food = -1, mouseStart = -1, catStart = -1;
        List<Integer> openCells = new ArrayList<>();
        List<List<Integer>> mouseMoves = new ArrayList<>(), catMoves = new ArrayList<>();
        for (int cell = 0; cell < cells; cell++) {
            char mark = grid[cell / cols].charAt(cell % cols);
            if (mark == 'F') food = cell;
            if (mark == 'M') mouseStart = cell;
            if (mark == 'C') catStart = cell;
            if (mark != '#') openCells.add(cell);
            mouseMoves.add(reach(grid, cell, mouseJump));
            catMoves.add(reach(grid, cell, catJump));
        }

        // won[turn][mouse][cat] is 1 once the mouse is known to win from there. At first, only when it is on the food.
        int[][][] won = new int[2][cells][cells];
        for (int cat : openCells) {
            if (food >= 0 && cat != food) won[MOUSE_TURN][food][cat] = won[CAT_TURN][food][cat] = 1;
        }

        while (true) {
            // Go over every position that is not won yet, using only what earlier sweeps found.
            List<int[]> found = new ArrayList<>();
            for (int mouse : openCells) {
                for (int cat : openCells) {
                    if (mouse == cat || mouse == food || cat == food) continue;
                    if (won[MOUSE_TURN][mouse][cat] == 0) {
                        // The mouse moves: one move into a won position is enough.
                        int goodMoves = 0;
                        for (int spot : mouseMoves.get(mouse)) goodMoves += won[CAT_TURN][spot][cat];
                        if (goodMoves > 0) found.add(new int[] {MOUSE_TURN, mouse, cat});
                    }
                    if (won[CAT_TURN][mouse][cat] == 0) {
                        // The cat moves: the mouse wins only if every cat move ends in a won position.
                        int goodMoves = 0;
                        for (int spot : catMoves.get(cat)) goodMoves += won[MOUSE_TURN][mouse][spot];
                        if (goodMoves == catMoves.get(cat).size()) found.add(new int[] {CAT_TURN, mouse, cat});
                    }
                }
            }
            if (found.isEmpty()) break;
            for (int[] position : found) won[position[0]][position[1]][position[2]] = 1;
        }
        return won[MOUSE_TURN][mouseStart][catStart] == 1;
    }
}
