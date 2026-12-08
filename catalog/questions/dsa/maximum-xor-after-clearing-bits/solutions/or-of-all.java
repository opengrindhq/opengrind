class Solution {
    public int maxXorAfterClearing(int[] nums) {
        int best = 0;
        for (int value : nums) {
            best |= value;
        }
        return best;
    }
}
