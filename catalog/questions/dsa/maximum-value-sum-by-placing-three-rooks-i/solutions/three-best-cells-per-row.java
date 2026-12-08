class Solution {
    public long maximumValueSum(int[][] board) {
        int rows = board.length, cols = board[0].length;
        // Each row keeps its three best cells: values and columns, best first.
        long[][] bestValue = new long[rows][3];
        int[][] bestColumn = new int[rows][3];
        for (int r = 0; r < rows; r++) {
            final int row = r;
            Integer[] order = new Integer[cols];
            for (int c = 0; c < cols; c++) order[c] = c;
            Arrays.sort(order, (a, b) -> Integer.compare(board[row][b], board[row][a]));
            for (int t = 0; t < 3; t++) {
                bestValue[r][t] = board[r][order[t]];
                bestColumn[r][t] = order[t];
            }
        }
        // Rows are sorted by their best cell, so the bound below only shrinks as the search goes on.
        Integer[] byBest = new Integer[rows];
        for (int r = 0; r < rows; r++) byBest[r] = r;
        Arrays.sort(byBest, (a, b) -> Long.compare(bestValue[b][0], bestValue[a][0]));
        long[][] value = new long[rows][];
        int[][] column = new int[rows][];
        for (int i = 0; i < rows; i++) {
            value[i] = bestValue[byBest[i]];
            column[i] = bestColumn[byBest[i]];
        }
        boolean found = false;
        long best = 0;
        for (int i = 0; i + 2 < rows; i++) {
            if (found && value[i][0] + value[i + 1][0] + value[i + 2][0] <= best) break;
            for (int j = i + 1; j + 1 < rows; j++) {
                if (found && value[i][0] + value[j][0] + value[j + 1][0] <= best) break;
                for (int k = j + 1; k < rows; k++) {
                    if (found && value[i][0] + value[j][0] + value[k][0] <= best) break;
                    for (int x = 0; x < 3; x++) {
                        for (int y = 0; y < 3; y++) {
                            if (column[j][y] == column[i][x]) continue;
                            for (int z = 0; z < 3; z++) {
                                if (column[k][z] == column[i][x] || column[k][z] == column[j][y]) continue;
                                long total = value[i][x] + value[j][y] + value[k][z];
                                if (!found || total > best) {
                                    best = total;
                                    found = true;
                                }
                            }
                        }
                    }
                }
            }
        }
        return best;
    }
}
