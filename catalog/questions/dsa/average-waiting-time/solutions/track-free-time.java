class Solution {
    public double averageWaitingTime(int[][] customers) {
        long freeAt = 0, total = 0;
        for (int[] c : customers) {
            long start = Math.max(freeAt, c[0]);
            freeAt = start + c[1];
            total += freeAt - c[0];
        }
        return (double) total / customers.length;
    }
}
