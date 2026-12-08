class Solution {
    public long countCells(long n, long q) {
        long low = Math.max(1L, q - n);
        long high = Math.min(n, q - 1);
        return high - low + 1;
    }
}
