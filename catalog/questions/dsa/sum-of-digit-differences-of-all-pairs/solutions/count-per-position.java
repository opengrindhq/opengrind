class Solution {
    public long sumDigitDifferences(int[] nums) {
        long n = nums.length;
        int width = String.valueOf(nums[0]).length();
        long total = 0;
        long power = 1;
        for (int pos = 0; pos < width; pos++) {
            long[] counts = new long[10];
            for (int x : nums) {
                counts[(int) ((x / power) % 10)]++;
            }
            long same = 0;
            for (long c : counts) same += c * c;
            total += (n * n - same) / 2;
            power *= 10;
        }
        return total;
    }
}
