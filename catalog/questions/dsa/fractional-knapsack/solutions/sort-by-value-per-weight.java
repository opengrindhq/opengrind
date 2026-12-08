class Solution {
    public double fractionalKnapsack(int[] values, int[] weights, int capacity) {
        Integer[] order = new Integer[values.length];
        for (int i = 0; i < order.length; i++) {
            order[i] = i;
        }
        // Highest value per unit of weight first: each unit of room goes to the best item still left.
        Arrays.sort(order, (a, b) -> Double.compare((double) values[b] / weights[b], (double) values[a] / weights[a]));
        double total = 0;
        long left = capacity;
        for (int i : order) {
            if (left == 0) break;
            long take = Math.min(weights[i], left);
            total += (double) values[i] * take / weights[i];
            left -= take;
        }
        return Math.round(total * 1e6) / 1e6;
    }
}
