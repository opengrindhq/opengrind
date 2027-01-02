class Solution {
    public int maxDistance(int[] nums) {
        Map<Integer, Integer> first = new HashMap<>();
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (!first.containsKey(value)) {
                first.put(value, i);  // written once, so it stays the earliest copy
            }
            int start = first.get(value);
            int gap = i - start;  // 0 when this is the first copy
            best = Math.max(best, gap);
        }
        return best;
    }
}
