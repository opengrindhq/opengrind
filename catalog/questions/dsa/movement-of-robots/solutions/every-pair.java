class Solution {
    public int sumDistance(int[] nums, String s, int d) {
        final long MOD = 1000000007L;
        int n = nums.length;
        // Walk every robot straight on, as if nobody ever turned around.
        long[] ends = new long[n];
        for (int i = 0; i < n; i++) {
            ends[i] = (long) nums[i] + (s.charAt(i) == 'R' ? d : -d);
        }
        long total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long gap = Math.abs(ends[i] - ends[j]);
                total = (total + gap) % MOD;
            }
        }
        return (int) total;
    }
}
