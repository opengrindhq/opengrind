class Solution {
    // Third-smallest value of nums[from..end-1].
    private int thirdSmallest(int[] nums, int from, int end) {
        int[] piece = Arrays.copyOfRange(nums, from, end);
        Arrays.sort(piece);
        return piece[2];
    }

    // Highest total for the first `end` values.
    private long best(int[] nums, int end) {
        long whole = thirdSmallest(nums, 0, end);  // keep them all in one piece
        long total = whole;
        for (int cut = 3; cut <= end - 3; cut++) {
            int score = thirdSmallest(nums, cut, end);  // the last piece, after the cut
            long before = best(nums, cut);
            long offer = before + score;
            total = Math.max(total, offer);
        }
        return total;
    }

    public long maxThirdSum(int[] nums) {
        int n = nums.length;
        if (n < 3) return -1;
        return best(nums, n);
    }
}
