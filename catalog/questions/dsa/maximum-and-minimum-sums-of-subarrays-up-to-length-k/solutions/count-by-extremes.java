class Solution {
    public long minMaxSubarraySum(int[] nums, int k) {
        int n = nums.length;
        long K = k - 1;
        long total = 0;
        for (int pass = 0; pass < 2; pass++) {
            boolean isMax = pass == 0;
            int[] L = new int[n];
            int[] R = new int[n];
            Deque<Integer> st = new ArrayDeque<>();
            for (int i = 0; i < n; i++) {
                while (!st.isEmpty() && (isMax ? nums[st.peek()] < nums[i] : nums[st.peek()] > nums[i])) st.pop();
                L[i] = st.isEmpty() ? -1 : st.peek();
                st.push(i);
            }
            st.clear();
            for (int i = n - 1; i >= 0; i--) {
                while (!st.isEmpty() && (isMax ? nums[st.peek()] <= nums[i] : nums[st.peek()] >= nums[i])) st.pop();
                R[i] = st.isEmpty() ? n : st.peek();
                st.push(i);
            }
            for (int i = 0; i < n; i++) {
                long A = i - L[i];
                long B = R[i] - i;
                long cnt = tri(K) - tri(K - A) - tri(K - B) + tri(K - A - B);
                total += nums[i] * cnt;
            }
        }
        return total;
    }

    // Pairs (x, y) with x, y >= 0 and x + y <= m.
    private static long tri(long m) {
        return m >= 0 ? (m + 1) * (m + 2) / 2 : 0;
    }
}
