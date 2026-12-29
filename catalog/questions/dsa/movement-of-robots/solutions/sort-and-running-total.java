class Solution {
    public int sumDistance(int[] nums, String s, int d) {
        final long MOD = 1000000007L;
        int n = nums.length;
        long[] ends = new long[n];
        for (int i = 0; i < n; i++) {
            ends[i] = (long) nums[i] + (s.charAt(i) == 'R' ? d : -d);
        }
        Arrays.sort(ends);

        long total = 0;
        long prefix = 0; // the sum of the earlier ends
        for (int i = 0; i < n; i++) {
            long p = ends[i];
            // The distance from p to every earlier end, all at once.
            long block = p * i;
            long added = block - prefix;
            total = (total + added) % MOD;
            prefix += p;
        }
        return (int) total;
    }
}
