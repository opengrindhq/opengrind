class Solution {
    public int maxFrequency(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int best = 0;
        for (int right = 0; right < values.length; right++) {
            int target = values[right], cost = 0, size = 0;
            for (int left = right; left >= 0; left--) {
                // values[left] joins the group: it needs this many steps to reach the target.
                cost += target - values[left];
                if (cost > k) break;
                size = right - left + 1;
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
