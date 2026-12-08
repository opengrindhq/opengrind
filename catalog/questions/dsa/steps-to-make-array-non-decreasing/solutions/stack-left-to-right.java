class Solution {
    public int totalSteps(int[] nums) {
        int n = nums.length;
        int[] removedIn = new int[n];  // the step in which nums[i] is removed; 0 if it never is
        Deque<Integer> stack = new ArrayDeque<>();  // indices whose removal is still open, to be settled by later values
        int best = 0;
        for (int i = 0; i < n; i++) {
            int wait = 0;
            while (!stack.isEmpty() && nums[stack.peek()] <= nums[i]) {
                wait = Math.max(wait, removedIn[stack.pop()]);
            }
            if (!stack.isEmpty()) removedIn[i] = wait + 1;
            best = Math.max(best, removedIn[i]);
            stack.push(i);
        }
        return best;
    }
}
