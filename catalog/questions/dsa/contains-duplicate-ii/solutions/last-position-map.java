class Solution {
    public boolean containsNearbyDuplicate(int[] nums, int k) {
        Map<Integer, Integer> lastSeen = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            Integer last = lastSeen.get(nums[i]);
            if (last != null && i - last <= k) return true;
            lastSeen.put(nums[i], i);
        }
        return false;
    }
}
