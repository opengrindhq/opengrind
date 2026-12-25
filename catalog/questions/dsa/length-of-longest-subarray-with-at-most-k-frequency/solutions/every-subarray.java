class Solution {
    public int maxSubarrayLength(int[] nums, int k) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            Map<Integer, Integer> counts = new HashMap<>();
            for (int end = start; end < nums.length; end++) {
                int value = nums[end];
                counts.merge(value, 1, Integer::sum);
                if (counts.get(value) > k) break;
                int length = end - start + 1;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
