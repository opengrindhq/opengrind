class Solution {
    public int halveArray(int[] nums) {
        // The reverse order puts the biggest number in front.
        PriorityQueue<Double> heap = new PriorityQueue<>(Collections.reverseOrder());
        double total = 0;
        for (int x : nums) {
            heap.add((double) x);
            total += x;
        }
        double goal = total / 2;
        double removed = 0;
        int ops = 0;
        while (removed < goal) {
            double biggest = heap.poll();
            double half = biggest / 2;  // one half leaves the sum, the other goes back
            heap.add(half);
            removed += half;
            ops++;
        }
        return ops;
    }
}
