class Solution {
    public long countNonDecreasingSubarrays(int[] nums, int k) {
        int n = nums.length;
        // nextGreater[i]: first index after i holding a larger value (n if there is none).
        int[] nextGreater = new int[n];
        Arrays.fill(nextGreater, n);
        int[] open = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[open[top - 1]] < nums[i]) {
                nextGreater[open[--top]] = i;
            }
            open[top++] = i;
        }
        long[] chain = new long[n + 1];
        long[] prefix = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            chain[i] = (long) nums[i] * (nextGreater[i] - i) + chain[nextGreater[i]];
        }
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

        long total = 0;
        int left = 0;
        ArrayDeque<Integer> window = new ArrayDeque<>();
        for (int right = 0; right < n; right++) {
            while (!window.isEmpty() && nums[window.peekLast()] < nums[right]) window.pollLast();
            window.addLast(right);
            while (true) {
                while (window.peekFirst() < left) window.pollFirst();
                int peak = window.peekFirst();
                long highs = chain[left] - chain[peak] + (long) nums[peak] * (right - peak + 1);
                long cost = highs - (prefix[right + 1] - prefix[left]);
                if (cost <= k) break;
                left++;
            }
            total += right - left + 1;
        }
        return total;
    }
}
