class Solution {
    private final List<int[]> pieces = new ArrayList<>();
    private long ways = 0;

    public int numberOfGoodSubarraySplits(int[] nums) {
        final long MOD = 1_000_000_007L;
        pieces.clear();
        ways = 0;
        cutFrom(nums, 0);
        return (int) (ways % MOD);
    }

    private void cutFrom(int[] nums, int start) {
        if (start == nums.length) {
            ways++;
            return;
        }
        int ones = 0;
        for (int end = start; end < nums.length; end++) {
            ones += nums[end];
            if (ones == 2) break;
            if (ones == 1) {
                // This piece holds one 1, so it may end here. Then cut the rest in every way.
                pieces.add(Arrays.copyOfRange(nums, start, end + 1));
                cutFrom(nums, end + 1);
                pieces.remove(pieces.size() - 1);
            }
        }
    }
}
