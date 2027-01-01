class Solution {
    public long countCells(long n, long q) {
        long count = 0;
        for (long row = 1; row <= n; row++) {
            long column = q - row;
            if (1 <= column && column <= n) count++;
        }
        return count;
    }
}
