class Solution {
    public double maxAverageRatio(int[][] classes, int extraStudents) {
        // Max-heap of {gain, passes, total}, largest gain at the top.
        PriorityQueue<double[]> heap = new PriorityQueue<>((a, b) -> Double.compare(b[0], a[0]));
        for (int[] c : classes) {
            heap.add(new double[] {gain(c[0], c[1]), c[0], c[1]});
        }
        for (int k = 0; k < extraStudents; k++) {
            double[] top = heap.poll();
            int p = (int) top[1] + 1;
            int t = (int) top[2] + 1;
            heap.add(new double[] {gain(p, t), p, t});
        }
        double total = 0;
        for (double[] entry : heap) {
            total += entry[1] / entry[2];
        }
        return total / classes.length;
    }

    private double gain(int p, int t) {
        return (double) (p + 1) / (t + 1) - (double) p / t;
    }
}
