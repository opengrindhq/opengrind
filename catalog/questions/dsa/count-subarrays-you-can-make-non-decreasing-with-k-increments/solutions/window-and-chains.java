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
        // chain[i]: the running highs from i to the end, added up.
        long[] chain = new long[n + 1];
        long[] prefix = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            int stop = nextGreater[i];
            long own = (long) nums[i] * (stop - i); // nums[i] stays the highest until stop
            chain[i] = own + chain[stop];
        }
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

        long total = 0;
        int left = 0;
        // Indices that can still be the highest, values never rising.
        ArrayDeque<Integer> window = new ArrayDeque<>();
        for (int right = 0; right < n; right++) {
            while (!window.isEmpty() && nums[window.peekLast()] < nums[right]) window.pollLast();
            window.addLast(right);
            while (true) {
                while (window.peekFirst() < left) window.pollFirst();
                int peak = window.peekFirst();
                int high = nums[peak];
                long before = chain[left] - chain[peak]; // running highs from left up to the peak
                long flat = (long) high * (right - peak + 1); // from the peak on, the high stays the same
                long values = prefix[right + 1] - prefix[left];
                long cost = before + flat - values;
                if (cost <= k) break;
                int gone = left; // left and every later right cost too much
                left = gone + 1;
            }
            int count = right - left + 1; // left and every start after it
            total += count;
        }
        return total;
    }
}
