class Solution {
    public double mincostToHireWorkers(int[] quality, int[] wage, int k) {
        int n = quality.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        // Compare wage/quality exactly by cross-multiplying, so equal rates never look different.
        Arrays.sort(order, (a, b) -> Long.compare((long) wage[a] * quality[b], (long) wage[b] * quality[a]));
        PriorityQueue<Integer> group = new PriorityQueue<>(Collections.reverseOrder());  // max-heap of qualities
        long total = 0;
        double best = Double.MAX_VALUE;
        for (int i : order) {
            double rate = (double) wage[i] / quality[i];
            group.add(quality[i]);
            total += quality[i];
            if (group.size() > k) total -= group.poll();
            if (group.size() == k) best = Math.min(best, rate * total);
        }
        return best;
    }
}
