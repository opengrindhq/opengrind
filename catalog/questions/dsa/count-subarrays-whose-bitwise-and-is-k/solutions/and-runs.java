class Solution {
    public long countSubarrays(int[] nums, int k) {
        long total = 0;
        // {AND value, subarrays ending here with that AND}, nearest start first.
        List<long[]> runs = new ArrayList<>();
        for (int x : nums) {
            List<long[]> updated = new ArrayList<>();
            updated.add(new long[]{x, 1});
            for (long[] run : runs) {
                long joined = run[0] & x;
                long[] last = updated.get(updated.size() - 1);
                if (last[0] == joined) last[1] += run[1];
                else updated.add(new long[]{joined, run[1]});
            }
            runs = updated;
            for (long[] run : runs) {
                if (run[0] == k) total += run[1];
            }
        }
        return total;
    }
}
