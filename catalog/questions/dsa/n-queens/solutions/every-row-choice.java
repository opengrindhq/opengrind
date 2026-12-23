class Solution {
    public List<List<String>> solveNQueens(int n) {
        List<List<String>> boards = new ArrayList<>();
        int[] columns = new int[n]; // columns[row] is that row's queen
        while (true) {
            if (!clashes(columns, n)) {
                List<String> board = new ArrayList<>();
                for (int c : columns) {
                    char[] line = new char[n];
                    Arrays.fill(line, '.');
                    line[c] = 'Q';
                    board.add(new String(line));
                }
                boards.add(board);
            }
            // The next combination: count up, with the last row turning fastest.
            int row = n - 1;
            while (row >= 0 && columns[row] == n - 1) columns[row--] = 0;
            if (row < 0) return boards;
            columns[row]++;
        }
    }

    private boolean clashes(int[] columns, int n) {
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int apart = Math.abs(columns[i] - columns[j]);
                if (apart == 0 || apart == j - i) return true;
            }
        }
        return false;
    }
}
