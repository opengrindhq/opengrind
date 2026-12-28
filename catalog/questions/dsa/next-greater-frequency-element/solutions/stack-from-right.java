class Solution {
    public int[] nextGreaterFrequency(int[] nums) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : nums) freq.merge(x, 1, Integer::sum);
        int n = nums.length;
        int[] counts = new int[n]; // how often the value at each position appears
        for (int i = 0; i < n; i++) counts[i] = freq.get(nums[i]);
        int[] result = new int[n];
        Arrays.fill(result, -1);
        Deque<Integer> stack = new ArrayDeque<>(); // positions that can still be an answer, the nearest on top
        for (int i = n - 1; i >= 0; i--) {
            // Position i is nearer to everyone on the left, and at least as high.
            while (!stack.isEmpty() && counts[stack.peek()] <= counts[i]) stack.pop();
            if (!stack.isEmpty()) {
                int j = stack.peek();
                result[i] = nums[j];
            }
            stack.push(i);
        }
        return result;
    }
}
