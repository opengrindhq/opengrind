class Solution {
    private static final int ROUNDS = 60; // each round keeps two thirds of a range

    private double totalAt(int[][] positions, double x, double y) {
        double sum = 0;
        for (int[] p : positions) sum += Math.sqrt((p[0] - x) * (p[0] - x) + (p[1] - y) * (p[1] - y));
        return sum;
    }

    // The smallest total for a centre anywhere on the vertical line at x.
    private double bestOnLine(int[][] positions, double x) {
        double low = positions[0][1], high = positions[0][1];
        for (int[] p : positions) {
            low = Math.min(low, p[1]);
            high = Math.max(high, p[1]);
        }
        for (int round = 0; round < ROUNDS; round++) {
            double a = low + (high - low) / 3;
            double b = high - (high - low) / 3;
            if (totalAt(positions, x, a) <= totalAt(positions, x, b)) high = b;
            else low = a;
        }
        return totalAt(positions, x, (low + high) / 2);
    }

    public double getMinDistSum(int[][] positions) {
        double low = positions[0][0], high = positions[0][0];
        for (int[] p : positions) {
            low = Math.min(low, p[0]);
            high = Math.max(high, p[0]);
        }
        for (int round = 0; round < ROUNDS; round++) {
            double a = low + (high - low) / 3;
            double b = high - (high - low) / 3;
            if (bestOnLine(positions, a) <= bestOnLine(positions, b)) high = b;
            else low = a;
        }
        return bestOnLine(positions, (low + high) / 2);
    }
}
