class Solution {
    public List<List<Integer>> spiralWalk(int rows, int cols, int rStart, int cStart) {
        // East, south, west, north: clockwise on screen, since rows grow downward.
        int[][] moves = {{0, 1}, {1, 0}, {0, -1}, {-1, 0}};
        int total = rows * cols;
        List<List<Integer>> cells = new ArrayList<>();
        int row = rStart, col = cStart;
        cells.add(List.of(row, col));
        int leg = 1, turn = 0;
        while (cells.size() < total) {
            // Each leg length is used for two legs in a row.
            for (int pass = 0; pass < 2; pass++) {
                int dr = moves[turn][0], dc = moves[turn][1];
                for (int step = 0; step < leg; step++) {
                    row += dr;
                    col += dc;
                    boolean inside = row >= 0 && row < rows && col >= 0 && col < cols;
                    if (inside) {
                        cells.add(List.of(row, col));
                        if (cells.size() == total) {
                            return cells;
                        }
                    }
                }
                turn = (turn + 1) % 4;
            }
            leg++;
        }
        return cells;
    }
}
