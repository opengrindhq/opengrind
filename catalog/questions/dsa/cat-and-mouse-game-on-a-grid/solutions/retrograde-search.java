class Solution {
    private static final int UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;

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

        // A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
        int[][][] result = new int[2][cells][cells];
        int[][][] movesLeft = new int[2][cells][cells];
        Queue<int[]> queue = new ArrayDeque<>();
        for (int mouse : openCells) {
            for (int cat : openCells) {
                for (int turn = 0; turn < 2; turn++) {
                    movesLeft[turn][mouse][cat] = turn == 0 ? mouseMoves.get(mouse).size() : catMoves.get(cat).size();
                    if (cat == mouse || cat == food) result[turn][mouse][cat] = CAT_WINS;
                    else if (mouse == food) result[turn][mouse][cat] = MOUSE_WINS;
                    if (result[turn][mouse][cat] != UNDECIDED) queue.add(new int[] {mouse, cat, turn});
                }
            }
        }

        // First settled, first looked at.
        while (!queue.isEmpty()) {
            int[] position = queue.poll();
            int mouse = position[0], cat = position[1], turn = position[2];
            int winner = result[turn][mouse][cat];
            if (turn == 1) {
                // The mouse has just moved here from `before`, so settle the position it moved from.
                for (int before : mouseMoves.get(mouse)) {
                    if (result[0][before][cat] != UNDECIDED) continue;
                    movesLeft[0][before][cat]--;
                    if (winner == MOUSE_WINS || movesLeft[0][before][cat] == 0) {
                        result[0][before][cat] = winner;
                        queue.add(new int[] {before, cat, 0});
                    }
                }
            } else {
                // The cat has just moved here from `before`, so settle the position it moved from.
                for (int before : catMoves.get(cat)) {
                    if (result[1][mouse][before] != UNDECIDED) continue;
                    movesLeft[1][mouse][before]--;
                    if (winner == CAT_WINS || movesLeft[1][mouse][before] == 0) {
                        result[1][mouse][before] = winner;
                        queue.add(new int[] {mouse, before, 1});
                    }
                }
            }
        }

        // A position still undecided is one where the mouse can't force its way to the food, so the cat wins it.
        return result[0][mouseStart][catStart] == MOUSE_WINS;
    }
}
