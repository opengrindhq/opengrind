class Solution {
    public double fractionalKnapsack(int[] values, int[] weights, int capacity) {
        int n = values.length;
        double[] rates = new double[n];
        List<Integer> unused = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            rates[i] = (double) values[i] / weights[i];
            unused.add(i);
        }
        double total = 0;
        int filled = 0;
        while (!unused.isEmpty() && filled < capacity) {
            int at = 0;
            for (int k = 1; k < unused.size(); k++) {
                if (rates[unused.get(k)] > rates[unused.get(at)]) at = k;
            }
            int best = unused.remove(at);
            int room = capacity - filled;
            int take = Math.min(weights[best], room);
            double gain = (double) values[best] * take / weights[best];
            total += gain;
            filled += take;
        }
        return Math.round(total * 1e6) / 1e6;
    }
}
