class Solution {
    public int[] nextGreaterElements(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        Arrays.fill(result, -1);
        Deque<Integer> waiting = new ArrayDeque<>();  // positions still waiting for a larger value; the smallest value is on top
        for (int step = 0; step < 2 * n; step++) {
            int i = step % n;  // the second walk reads the same positions again
            int value = nums[i];
            while (!waiting.isEmpty() && nums[waiting.peek()] < value) {
                int j = waiting.pop();
                result[j] = value;
            }
            if (step < n) {
                waiting.push(i);
            }
        }
        return result;
    }
}
