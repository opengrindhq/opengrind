class Solution {
    public int maximumCount(int[] nums) {
        int positives = 0;
        int negatives = 0;
        for (int value : nums) {
            if (value > 0) positives++;
            else if (value < 0) negatives++;
        }
        return Math.max(positives, negatives);
    }
}
