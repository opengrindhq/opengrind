class Solution {
    public long maxScore(int[] nums1, int[] nums2, int k) {
        int n = nums1.length;
        long best = 0;
        for (int i = 0; i < n; i++) {
            // Every position whose nums2 value is at least the limit may be chosen.
            long limit = nums2[i];
            List<Integer> allowed = new ArrayList<>();
            for (int j = 0; j < n; j++) {
                if (nums2[j] >= limit) {
                    allowed.add(nums1[j]);
                }
            }
            allowed.sort(Collections.reverseOrder());
            long total = 0;
            for (int j = 0; j < Math.min(k, allowed.size()); j++) {
                total += allowed.get(j);
            }
            long score = total * limit;
            // It only counts when there were k positions to choose.
            if (allowed.size() >= k) {
                best = Math.max(best, score);
            }
        }
        return best;
    }
}
