class Solution {
    public boolean find132pattern(int[] nums) {
        int middle = Integer.MIN_VALUE;  // the largest value popped so far; a bigger one stands on its left
        Deque<Integer> stack = new ArrayDeque<>();  // values with no bigger one on their left yet, smallest on top
        for (int i = nums.length - 1; i >= 0; i--) {
            int value = nums[i];
            if (value < middle) {
                return true;
            }
            while (!stack.isEmpty() && stack.peek() < value) {
                middle = stack.pop();
            }
            stack.push(value);
        }
        return false;
    }
}
