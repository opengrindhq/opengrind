class Solution {
    public long countGood(int[] nums, int k) {
        long total = 0;
        for (int right = 0; right < nums.length; right++) {
            HashMap<Integer, Long> counts = new HashMap<>(); // how often each value appears in nums[left..right]
            long pairs = 0; // equal pairs in nums[left..right]
            int found = 0;
            for (int left = right; left >= 0; left--) {
                long copies = counts.getOrDefault(nums[left], 0L);
                pairs += copies; // this number pairs with each copy already inside
                counts.put(nums[left], copies + 1);
                if (pairs >= k) found++;
            }
            total += found;
        }
        return total;
    }
}
