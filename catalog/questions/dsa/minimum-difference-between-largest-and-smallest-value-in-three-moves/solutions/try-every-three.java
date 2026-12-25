class Solution {
    public int minDifference(int[] nums) {
        int n = nums.length;
        if (n <= 3) return 0; // every value can be changed
        int best = Integer.MAX_VALUE;
        for (int a = 0; a < n; a++) {
            for (int b = a + 1; b < n; b++) {
                for (int c = b + 1; c < n; c++) {
                    int low = Integer.MAX_VALUE, high = Integer.MIN_VALUE;
                    for (int i = 0; i < n; i++) {
                        if (i == a || i == b || i == c) continue;
                        low = Math.min(low, nums[i]);
                        high = Math.max(high, nums[i]);
                    }
                    int gap = high - low;
                    best = Math.min(best, gap);
                }
            }
        }
        return best;
    }
}
