class Solution {
    public int findPairs(int[] nums, int k) {
        Set<List<Integer>> pairs = new HashSet<>();
        for (int i = 0; i + 1 < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int low = Math.min(nums[i], nums[j]);
                int high = Math.max(nums[i], nums[j]);
                int gap = high - low;
                if (gap == k) {
                    // Smaller value first, so a repeat is the same entry and the set drops it.
                    pairs.add(List.of(low, high));
                }
            }
        }
        return pairs.size();
    }
}
