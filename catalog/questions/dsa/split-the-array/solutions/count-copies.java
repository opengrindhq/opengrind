class Solution {
    public boolean isPossibleToSplit(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int seen = counts.merge(value, 1, Integer::sum);
            if (seen > 2) {
                return false;
            }
        }
        return true;
    }
}
