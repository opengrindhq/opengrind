class Solution {
    public long minCost(int[] houses) {
        int[] left = houses.clone(); // below zero: money still to move, above zero: room still free
        long total = 0;
        int white = 0;
        for (int black = 0; black < left.length; black++) {
            while (left[black] < 0) {
                while (left[white] <= 0) white++;
                int units = Math.min(-left[black], left[white]);
                int distance = Math.abs(white - black);
                long cost = (long) units * distance;
                left[black] += units;
                left[white] -= units;
                total += cost;
            }
        }
        return total;
    }
}
