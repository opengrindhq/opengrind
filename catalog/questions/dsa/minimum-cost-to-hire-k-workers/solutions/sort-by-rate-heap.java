class Solution {
    public double mincostToHireWorkers(int[] quality, int[] wage, int k) {
        int n = quality.length;
        double[] rates = new double[n];  // the least each worker takes per unit of quality
        for (int i = 0; i < n; i++) rates[i] = (double) wage[i] / quality[i];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Double.compare(rates[a], rates[b]));
        // A max-heap: the top is the largest quality in the group.
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        long total = 0;
        double best = Double.MAX_VALUE;
        for (int i : order) {
            double rate = rates[i];  // the highest rate so far, so everyone in the heap accepts it
            heap.add(quality[i]);
            total += quality[i];
            if (heap.size() > k) {
                int dropped = heap.poll();
                total -= dropped;
            }
            if (heap.size() == k) {
                double cost = rate * total;
                best = Math.min(best, cost);
            }
        }
        return best;
    }
}
