class Solution {
    public long countSubarrays(int[] nums, int k) {
        long total = 0;
        // {AND value, how many subarrays ending here give it}, nearest start first.
        List<int[]> runs = new ArrayList<>();
        for (int x : nums) {
            List<int[]> joined = new ArrayList<>();
            joined.add(new int[]{x, 1});
            for (int[] run : runs) joined.add(new int[]{run[0] & x, run[1]});

            List<int[]> merged = new ArrayList<>();
            int found = 0;
            for (int[] run : joined) {
                int value = run[0], count = run[1];
                int last = merged.size() - 1;
                if (last >= 0 && merged.get(last)[0] == value) merged.get(last)[1] += count;
                else merged.add(new int[]{value, count});
                if (value == k) found += count;
            }
            runs = merged;
            total += found;
        }
        return total;
    }
}
