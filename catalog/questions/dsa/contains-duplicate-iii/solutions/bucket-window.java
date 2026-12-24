class Solution {
    public boolean containsNearbyAlmostDuplicate(int[] nums, int indexDiff, int valueDiff) {
        long width = (long) valueDiff + 1;
        Map<Long, Long> buckets = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            long x = nums[i];
            long b = Math.floorDiv(x, width);
            if (buckets.containsKey(b)) return true;
            long below = b - 1, above = b + 1;
            if (buckets.containsKey(below)) {
                long keptBelow = buckets.get(below);
                long gapBelow = x - keptBelow;
                if (gapBelow <= valueDiff) return true;
            }
            if (buckets.containsKey(above)) {
                long keptAbove = buckets.get(above);
                long gapAbove = keptAbove - x;
                if (gapAbove <= valueDiff) return true;
            }
            buckets.put(b, x);
            if (i >= indexDiff) {
                long old = nums[i - indexDiff];
                long oldBucket = Math.floorDiv(old, width);
                buckets.remove(oldBucket);
            }
        }
        return false;
    }
}
