class Solution {
    public long minOperations(int[] nums) {
        long up = cost(nums, 1);
        long down = cost(nums, -1);
        return Math.min(up, down);
    }

    private long cost(int[] nums, int sign) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder()); // kept numbers, times sign
        long total = 0;
        for (int x : nums) {
            heap.add(sign * x);
            int top = sign * heap.peek(); // largest kept number when rising, smallest when falling
            int gap = sign * (top - x);
            if (gap > 0) {
                total += gap;
                heap.poll(); // top leaves, x goes in a second time
                heap.add(sign * x);
            }
        }
        return total;
    }
}
