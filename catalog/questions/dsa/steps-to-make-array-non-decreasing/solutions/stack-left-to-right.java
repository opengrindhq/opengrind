class Solution {
    public int totalSteps(int[] nums) {
        int n = nums.length;
        int[] removedIn = new int[n];  // the step in which nums[i] is removed; 0 if it never is
        Deque<Integer> stack = new ArrayDeque<>();  // indices of elements a later one may still have to wait for, or be removed by
        int best = 0;
        for (int i = 0; i < n; i++) {
            int wait = 0;
            while (!stack.isEmpty() && nums[stack.peek()] <= nums[i]) {
                int top = stack.pop();
                wait = Math.max(wait, removedIn[top]);
            }
            if (!stack.isEmpty()) removedIn[i] = wait + 1;
            best = Math.max(best, removedIn[i]);
            stack.push(i);
        }
        return best;
    }
}
