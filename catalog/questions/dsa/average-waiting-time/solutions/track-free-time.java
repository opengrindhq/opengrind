class Solution {
    public double averageWaitingTime(int[][] customers) {
        long freeAt = 0, total = 0;
        for (int[] customer : customers) {
            int arrival = customer[0], cookTime = customer[1];
            long start = Math.max(freeAt, arrival);
            freeAt = start + cookTime;
            long wait = freeAt - arrival;
            total += wait;
        }
        return (double) total / customers.length;
    }
}
