class Solution {
    public long maxScore(int[] nums, int x) {
        long NEG = -(1L << 60);
        long[] best = {NEG, NEG};  // best[p] is the highest score of a walk ending on parity p
        best[nums[0] % 2] = nums[0];
        long answer = nums[0];
        for (int j = 1; j < nums.length; j++) {
            int p = nums[j] % 2;
            // Come from the same parity for free, or from the other parity and pay x.
            long stay = best[p];
            long other = best[1 - p];
            long cross = other - x;
            long here = Math.max(stay, cross) + nums[j];
            best[p] = Math.max(best[p], here);
            answer = Math.max(answer, here);
        }
        return answer;
    }
}
