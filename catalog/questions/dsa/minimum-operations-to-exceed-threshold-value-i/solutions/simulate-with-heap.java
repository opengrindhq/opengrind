import java.util.PriorityQueue;

class Solution {
    public int minOperations(int[] nums, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>();
        for (int value : nums) {
            heap.add(value);
        }
        int operations = 0;
        while (!heap.isEmpty() && heap.peek() < k) {
            heap.poll();
            operations++;
        }
        return operations;
    }
}
