class Solution {
    public int[] nextGreaterFrequency(int[] nums) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : nums) freq.merge(x, 1, Integer::sum);
        int n = nums.length;
        int[] result = new int[n];
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = n - 1; i >= 0; i--) {
            int count = freq.get(nums[i]);
            while (!stack.isEmpty() && freq.get(nums[stack.peek()]) <= count) stack.pop();
            result[i] = stack.isEmpty() ? -1 : nums[stack.peek()];
            stack.push(i);
        }
        return result;
    }
}
