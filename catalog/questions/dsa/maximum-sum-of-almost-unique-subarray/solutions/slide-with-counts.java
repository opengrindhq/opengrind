class Solution {
    public long maxSum(int[] nums, int m, int k) {
        HashMap<Integer, Integer> counts = new HashMap<>(); // each value in the window -> how many copies are inside
        long total = 0, best = 0;
        for (int i = 0; i < nums.length; i++) {
            int joining = nums[i];
            counts.merge(joining, 1, Integer::sum);
            total += joining;
            if (i >= k) {
                int old = i - k; // the position that leaves
                int leaving = nums[old];
                total -= leaving;
                int left = counts.merge(leaving, -1, Integer::sum);
                if (left == 0) counts.remove(leaving); // the last copy left
            }
            if (i >= k - 1) {
                int distinct = counts.size();
                if (distinct >= m) best = Math.max(best, total);
            }
        }
        return best;
    }
}
