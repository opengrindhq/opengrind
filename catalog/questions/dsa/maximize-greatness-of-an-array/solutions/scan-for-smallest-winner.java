class Solution {
    public int maximizeGreatness(int[] nums) {
        boolean[] used = new boolean[nums.length];
        int wins = 0;
        for (int target : nums) {
            int best = -1;  // index of the smallest unused value that beats target
            for (int j = 0; j < nums.length; j++) {
                int value = nums[j];
                if (!used[j] && value > target && (best == -1 || value < nums[best])) {
                    best = j;
                }
            }
            if (best != -1) {
                used[best] = true;
                wins++;
            }
        }
        return wins;
    }
}
