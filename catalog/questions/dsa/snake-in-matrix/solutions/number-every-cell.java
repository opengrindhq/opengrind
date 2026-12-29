class Solution {
    public int finalPositionOfSnake(int n, String[] commands) {
        int[][] cells = new int[n][n];
        int number = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) cells[r][c] = number++;
        }
        int row = 0, col = 0;
        for (String command : commands) {
            if (command.equals("UP")) row--;
            else if (command.equals("DOWN")) row++;
            else if (command.equals("LEFT")) col--;
            else col++;
        }
        return cells[row][col];
    }
}
