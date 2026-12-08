class Solution {
    public int rob(int[] nums) {
        int taken = 0, skipped = 0;
        for (int money : nums) {
            int nextSkipped = Math.max(taken, skipped);
            taken = skipped + money;
            skipped = nextSkipped;
        }
        return Math.max(taken, skipped);
    }
}
