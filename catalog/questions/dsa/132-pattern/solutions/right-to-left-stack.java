class Solution {
    public boolean find132pattern(int[] nums) {
        int bestTwo = Integer.MIN_VALUE;  // largest middle candidate popped so far
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int i = nums.length - 1; i >= 0; i--) {
            if (nums[i] < bestTwo) {
                return true;
            }
            while (!waiting.isEmpty() && waiting.peek() < nums[i]) {
                bestTwo = waiting.pop();
            }
            waiting.push(nums[i]);
        }
        return false;
    }
}
