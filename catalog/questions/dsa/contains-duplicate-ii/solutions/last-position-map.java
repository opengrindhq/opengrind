class Solution {
    public boolean containsNearbyDuplicate(int[] nums, int k) {
        Map<Integer, Integer> lastSeen = new HashMap<>();
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            Integer last = lastSeen.get(value); // the nearest earlier copy, if there is one
            if (last != null) {
                int gap = i - last;
                if (gap <= k) {
                    return true;
                }
            }
            lastSeen.put(value, i);
        }
        return false;
    }
}
