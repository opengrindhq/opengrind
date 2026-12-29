class Solution {
    private boolean repeats(int[] nums, int p, int j) {
        Set<Integer> kept = new HashSet<>();
        for (int i = 0; i < p; i++) kept.add(nums[i]);
        for (int i = j; i < nums.length; i++) kept.add(nums[i]);
        return kept.size() < p + nums.length - j;
    }

    public int minRemoval(int[] nums) {
        int n = nums.length;
        int best = n;
        for (int p = 0; p <= n; p++) {  // the front that stays is the first p values
            int j = p;  // the back that stays starts at j
            // Move j right until the values that stay are all different.
            while (j <= n && repeats(nums, p, j)) j++;
            if (j <= n) {
                int removed = j - p;
                best = Math.min(best, removed);
            }
        }
        return best;
    }
}
