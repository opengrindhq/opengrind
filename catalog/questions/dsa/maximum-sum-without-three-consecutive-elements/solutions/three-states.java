class Solution {
    public int maxSumNoThree(int[] nums) {
        long NEG = -1000000000000000000L;
        long skip = 0, one = NEG, two = NEG;
        for (int x : nums) {
            long nskip = Math.max(skip, Math.max(one, two));
            long none = skip + x;
            long ntwo = one + x;
            skip = nskip;
            one = none;
            two = ntwo;
        }
        return (int) Math.max(skip, Math.max(one, two));
    }
}
