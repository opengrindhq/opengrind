class Solution {
    public int maxSumWithOneNegation(int[] nums) {
        int keep = nums[0];
        int flip = -nums[0];
        int best = Math.max(keep, flip);
        for (int i = 1; i < nums.length; i++) {
            int x = nums[i];
            int newKeep = Math.max(keep + x, x);
            int newFlip = Math.max(Math.max(flip + x, keep - x), -x);
            keep = newKeep;
            flip = newFlip;
            best = Math.max(best, Math.max(keep, flip));
        }
        return best;
    }
}
