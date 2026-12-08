class Solution {
    public long countRectangles(int rows, int cols) {
        long horizontal = (long) (rows + 1) * rows / 2;
        long vertical = (long) (cols + 1) * cols / 2;
        return horizontal * vertical;
    }
}
