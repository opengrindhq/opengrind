class Solution {
    public int finalPositionOfSnake(int n, String[] commands) {
        int row = 0, col = 0;
        for (String command : commands) {
            if (command.equals("UP")) row--;
            else if (command.equals("DOWN")) row++;
            else if (command.equals("LEFT")) col--;
            else col++;
        }
        return row * n + col;
    }
}
