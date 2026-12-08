class Solution {
    public long coloredCells(int n) {
        long m = n;
        return 2 * m * m - 2 * m + 1;
    }
}
