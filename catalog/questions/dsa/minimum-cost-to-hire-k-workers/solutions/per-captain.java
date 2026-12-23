class Solution {
    public double mincostToHireWorkers(int[] quality, int[] wage, int k) {
        int n = quality.length;
        double[] rates = new double[n];  // the least each worker takes per unit of quality
        for (int i = 0; i < n; i++) rates[i] = (double) wage[i] / quality[i];
        double best = Double.MAX_VALUE;
        for (int i = 0; i < n; i++) {
            double rate = rates[i];  // worker i sets the rate for the whole group
            List<Integer> allowed = new ArrayList<>();
            for (int j = 0; j < n; j++) {
                if (rates[j] <= rate) allowed.add(quality[j]);
            }
            if (allowed.size() < k) continue;
            Collections.sort(allowed);
            // The k smallest qualities are the cheapest at this rate.
            long total = 0;
            for (int j = 0; j < k; j++) total += allowed.get(j);
            double cost = rate * total;
            best = Math.min(best, cost);
        }
        return best;
    }
}
