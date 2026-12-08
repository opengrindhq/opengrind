class Solution {
    public int sumDistance(int[] nums, String s, int d) {
        final long MOD = 1000000007L;
        int n = nums.length;
        long[] pos = new long[n];
        for (int i = 0; i < n; i++) {
            pos[i] = (long) nums[i] + (s.charAt(i) == 'R' ? d : -d);
        }
        Arrays.sort(pos);

        long total = 0, prefix = 0;
        for (int i = 0; i < n; i++) {
            // Distance from pos[i] to each earlier position, all added at once.
            total = (total + pos[i] * i - prefix) % MOD;
            prefix += pos[i];
        }
        return (int) total;
    }
}
