class Solution {
    public int getMaxLen(int[] nums) {
        int best = 0;
        int n = nums.length;
        for (int start = 0; start < n; start++) {
            int negatives = 0;
            for (int end = start; end < n; end++) {
                // A run through a zero has product 0, and so has every longer one.
                if (nums[end] == 0) break;
                if (nums[end] < 0) negatives++;
                int length = end - start + 1;
                int odd = negatives % 2;
                // An even count of negatives makes the product positive.
                if (odd == 0) best = Math.max(best, length);
            }
        }
        return best;
    }
}
