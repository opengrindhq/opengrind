class Solution {
    public long coloredCells(int n) {
        long total = 1;  // the first cell
        for (int minute = 2; minute <= n; minute++) {
            long steps = minute - 1;  // how far the new cells are from the first cell
            long added = 4 * steps;
            total += added;
        }
        return total;
    }
}
