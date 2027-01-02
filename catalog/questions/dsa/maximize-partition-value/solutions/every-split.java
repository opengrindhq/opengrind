class Solution {
    public int maxPartitionValue(int[] nums, int k) {
        int n = nums.length;
        int best = Integer.MIN_VALUE;
        // Each cut is the position where a new part starts.
        int[] cuts = new int[k - 1];
        for (int c = 0; c < k - 1; c++) cuts[c] = c + 1;
        while (true) {
            int together = 0;
            for (int p = 0; p < k; p++) {
                int a = p == 0 ? 0 : cuts[p - 1];
                int b = p == k - 1 ? n : cuts[p];
                int lo = nums[a], hi = nums[a], total = 0;
                for (int i = a; i < b; i++) {
                    total += nums[i];
                    lo = Math.min(lo, nums[i]);
                    hi = Math.max(hi, nums[i]);
                }
                together += total - lo + hi;
            }
            best = Math.max(best, together);
            // Move the last cut that still has room, and pack the cuts after it right behind it.
            int c = k - 2;
            while (c >= 0 && cuts[c] == n - k + 1 + c) c--;
            if (c < 0) return best;
            cuts[c]++;
            for (int d = c + 1; d < k - 1; d++) cuts[d] = cuts[d - 1] + 1;
        }
    }
}
