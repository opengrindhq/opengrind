class Solution {
    public long countRectangles(int rows, int cols) {
        long total = 0;
        for (int h = 1; h <= rows; h++) {
            for (int w = 1; w <= cols; w++) {
                long down = rows - h + 1;
                long across = cols - w + 1;
                long places = down * across;
                total += places;
            }
        }
        return total;
    }
}
