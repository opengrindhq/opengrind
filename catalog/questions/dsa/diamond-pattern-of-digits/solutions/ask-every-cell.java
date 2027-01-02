class Solution {
    public List<String> diamond(int n) {
        int width = 2 * n - 1;
        int middle = n - 1;
        char[][] canvas = new char[width][width];
        for (char[] cells : canvas) Arrays.fill(cells, ' ');
        for (int r = 0; r < width; r++) {
            int row_away = Math.abs(r - middle);
            for (int c = 0; c < width; c++) {
                int col_away = Math.abs(c - middle);
                int away = row_away + col_away;
                if (away <= middle) {
                    int p = c - row_away;
                    int digit = p % 9 + 1;
                    canvas[r][c] = (char) ('0' + digit);
                }
            }
        }
        List<String> lines = new ArrayList<>();
        for (char[] cells : canvas) lines.add(new String(cells).stripTrailing());
        return lines;
    }
}
