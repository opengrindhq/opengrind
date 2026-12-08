class Solution {
    public long countGood(int[] nums, int k) {
        HashMap<Integer, Long> counts = new HashMap<>();
        long pairs = 0;
        long total = 0;
        int left = 0;
        for (int right = 0; right < nums.length; right++) {
            long seen = counts.getOrDefault(nums[right], 0L);
            pairs += seen;
            counts.put(nums[right], seen + 1);
            while (pairs - (counts.get(nums[left]) - 1) >= k) {
                long c = counts.get(nums[left]);
                pairs -= c - 1;
                counts.put(nums[left], c - 1);
                left++;
            }
            if (pairs >= k) total += left + 1;
        }
        return total;
    }
}
