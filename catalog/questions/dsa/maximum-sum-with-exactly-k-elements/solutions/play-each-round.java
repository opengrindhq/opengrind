class Solution {
    public int maximizeSum(int[] nums, int k) {
        int[] values = nums.clone();
        int score = 0;
        for (int round = 0; round < k; round++) {
            // Find where the largest number in the list is now.
            int best = 0;
            for (int i = 1; i < values.length; i++) {
                if (values[i] > values[best]) {
                    best = i;
                }
            }
            int pick = values[best];
            score += pick;
            values[best] = pick + 1;
        }
        return score;
    }
}
