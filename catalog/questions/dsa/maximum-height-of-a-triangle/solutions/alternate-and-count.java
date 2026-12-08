class Solution {
    public int maxHeightOfTriangle(int red, int blue) {
        int best = 0;
        int[][] starts = {{red, blue}, {blue, red}};
        for (int[] start : starts) {
            int[] counts = {start[0], start[1]};
            int row = 0;
            while (true) {
                row++;
                int side = (row - 1) % 2;
                if (counts[side] < row) break;
                counts[side] -= row;
            }
            best = Math.max(best, row - 1);
        }
        return best;
    }
}
