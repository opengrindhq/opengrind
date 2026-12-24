class Solution {
    public double maxAverageRatio(int[][] classes, int extraStudents) {
        int n = classes.length;
        int[] passes = new int[n];
        int[] totals = new int[n];
        double[] gains = new double[n];
        // A max-heap of classes by gain. A class's gain only changes while it is out of the heap.
        PriorityQueue<Integer> heap = new PriorityQueue<>((a, b) -> Double.compare(gains[b], gains[a]));
        for (int i = 0; i < n; i++) {
            passes[i] = classes[i][0];
            totals[i] = classes[i][1];
            gains[i] = gain(passes[i], totals[i]);
            heap.add(i);
        }
        for (int k = 0; k < extraStudents; k++) {
            int i = heap.poll(); // the class with the largest gain
            passes[i]++;
            totals[i]++;
            gains[i] = gain(passes[i], totals[i]); // the only gain that changed
            heap.add(i);
        }
        double average = 0;
        for (int i = 0; i < n; i++) average += (double) passes[i] / totals[i] / n;
        return average;
    }

    // How much a class's ratio rises if one more student joins and passes.
    private double gain(int p, int t) {
        return (double) (p + 1) / (t + 1) - (double) p / t;
    }
}
