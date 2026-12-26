class Solution {
    public boolean isPossibleToSplit(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int copies = counts.merge(value, 1, Integer::sum);
            if (copies > 2) {
                return false;
            }
        }
        return true;
    }
}
