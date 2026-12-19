class Solution {
    public int rob(int[] nums) {
        int n = nums.length;
        int best = 0;
        for (int mask = 0; mask < (1 << n); mask++) {
            boolean ok = true;
            int total = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    if (n > 1 && (mask >> ((i + 1) % n) & 1) == 1) {
                        ok = false;
                        break;
                    }
                    total += nums[i];
                }
            }
            if (ok) {
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
