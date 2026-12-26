class Solution {
    public int numSubseq(int[] nums, int target) {
        final long MOD = 1000000007L;
        // Only short lists can finish, so 62 bits are plenty.
        int n = Math.min(nums.length, 62);
        long count = 0;
        for (long mask = 1; mask < (1L << n); mask++) {
            // Each bit of mask says whether that position is in the group.
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) chosen.add(nums[i]);
            }
            int smallest = Collections.min(chosen);
            int largest = Collections.max(chosen);
            int ends = smallest + largest;
            if (ends <= target) count++;
        }
        return (int) (count % MOD);
    }
}
