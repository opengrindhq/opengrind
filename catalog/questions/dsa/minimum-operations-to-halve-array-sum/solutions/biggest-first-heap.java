class Solution {
    public int halveArray(int[] nums) {
        PriorityQueue<Double> heap = new PriorityQueue<>(Collections.reverseOrder());
        double total = 0;
        for (int x : nums) {
            heap.add((double) x);
            total += x;
        }
        double removed = 0;
        int ops = 0;
        while (removed < total / 2) {
            double biggest = heap.poll();
            heap.add(biggest / 2);
            removed += biggest / 2;
            ops++;
        }
        return ops;
    }
}
