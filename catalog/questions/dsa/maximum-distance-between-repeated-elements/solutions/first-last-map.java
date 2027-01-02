class Solution {
    public int maxDistance(int[] nums) {
        Map<Integer, Integer> first = new HashMap<>();
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (first.containsKey(value)) {
                int start = first.get(value);  // never overwritten, so this is the earliest copy
                int gap = i - start;
                best = Math.max(best, gap);
            } else {
                first.put(value, i);
            }
        }
        return best;
    }
}
