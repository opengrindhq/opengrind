class Solution {
    public int countRangeSum(int[] nums, int lower, int upper) {
        long[] prefix = new long[nums.length + 1];
        for (int i = 0; i < nums.length; i++) prefix[i + 1] = prefix[i] + nums[i];
        int count = 0;
        for (int i = 0; i < prefix.length; i++) {
            for (int j = i + 1; j < prefix.length; j++) {
                // The numbers from position i up to, but not including, position j.
                long stretch = prefix[j] - prefix[i];
                boolean fits = lower <= stretch && stretch <= upper;
                if (fits) count++;
            }
        }
        return count;
    }
}
