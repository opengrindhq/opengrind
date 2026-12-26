class Solution {
    public long countRectangles(int rows, int cols) {
        long total = 0;
        for (int bottom = 0; bottom < rows; bottom++) {
            for (int top = bottom + 1; top <= rows; top++) {
                for (int left = 0; left < cols; left++) {
                    for (int right = left + 1; right <= cols; right++) {
                        total += 1;
                    }
                }
            }
        }
        return total;
    }
}
