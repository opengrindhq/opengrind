class Solution {
    public int[] nextGreaterElements(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        Arrays.fill(result, -1);
        Deque<Integer> waiting = new ArrayDeque<>();  // positions still waiting for a larger value
        for (int step = 0; step < 2 * n; step++) {
            int i = step % n;
            while (!waiting.isEmpty() && nums[waiting.peek()] < nums[i]) {
                result[waiting.pop()] = nums[i];
            }
            if (step < n) {
                waiting.push(i);
            }
        }
        return result;
    }
}
