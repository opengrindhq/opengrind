class Solution {
    public int maxSumNoThree(int[] nums) {
        long NEG = -1000000000000000000L;
        // The best sum for each run at the end: no run, a run of one, a run of two.
        long skip = 0, one = NEG, two = NEG;
        for (int x : nums) {
            long newSkip = Math.max(skip, Math.max(one, two));
            long newOne = skip + x;
            long newTwo = one + x;
            skip = newSkip;
            one = newOne;
            two = newTwo;
        }
        return (int) Math.max(skip, Math.max(one, two));
    }
}
