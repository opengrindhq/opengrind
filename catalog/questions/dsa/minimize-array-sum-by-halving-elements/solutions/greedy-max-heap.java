class Solution {
    public long minSumAfterHalving(int[] nums, int k) {
        // PriorityQueue keeps the smallest item in front, so the order is reversed.
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int x : nums) heap.add(x);
        for (int op = 0; op < k; op++) {
            int largest = heap.peek();
            int half = largest / 2;
            int saved = largest - half; // what this halving takes off the sum
            if (saved == 0) break;      // every element is 0
            heap.poll();
            heap.add(half);
        }
        long total = 0;
        for (int x : heap) total += x;
        return total;
    }
}
