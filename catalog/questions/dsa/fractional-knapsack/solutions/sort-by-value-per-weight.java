class Solution {
    public double fractionalKnapsack(int[] values, int[] weights, int capacity) {
        int n = values.length;
        // Highest value per unit of weight first: each unit of room goes to the best item still left.
        double[] rates = new double[n];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            rates[i] = (double) values[i] / weights[i];
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Double.compare(rates[b], rates[a]));
        double total = 0;
        int filled = 0;
        for (int i : order) {
            int room = capacity - filled;
            if (room == 0) break;
            int take = Math.min(weights[i], room);
            double gain = (double) values[i] * take / weights[i];
            total += gain;
            filled += take;
        }
        return Math.round(total * 1e6) / 1e6;
    }
}
