class Solution {
    public int maxDistance(int[] nums) {
        Map<Integer, Integer> first = new HashMap<>();
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            if (first.containsKey(nums[i])) {
                best = Math.max(best, i - first.get(nums[i]));
            } else {
                first.put(nums[i], i);
            }
        }
        return best;
    }
}
