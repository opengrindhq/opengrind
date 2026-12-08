class Solution {
    public boolean containsNearbyAlmostDuplicate(int[] nums, int indexDiff, int valueDiff) {
        long width = (long) valueDiff + 1;
        Map<Long, Long> buckets = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            long x = nums[i];
            long b = Math.floorDiv(x, width);
            if (buckets.containsKey(b)) return true;
            if (buckets.containsKey(b - 1) && x - buckets.get(b - 1) <= valueDiff) return true;
            if (buckets.containsKey(b + 1) && buckets.get(b + 1) - x <= valueDiff) return true;
            buckets.put(b, x);
            if (i >= indexDiff) buckets.remove(Math.floorDiv((long) nums[i - indexDiff], width));
        }
        return false;
    }
}
