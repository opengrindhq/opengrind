class Solution {
    public long sumDigitDifferences(int[] nums) {
        long n = nums.length;
        int width = String.valueOf(nums[0]).length();
        long square = n * n;  // every number set against every number, itself included
        long total = 0;
        long power = 1;
        for (int pos = 0; pos < width; pos++) {
            long[] counts = new long[10];
            for (int x : nums) {
                counts[(int) ((x / power) % 10)]++;
            }
            long[] cells = new long[10];
            long same = 0;
            for (int d = 0; d < 10; d++) {
                cells[d] = counts[d] * counts[d];  // numbers that share a digit agree in this many cells of the square
                same += cells[d];
            }
            long differ = (square - same) / 2;  // the square holds each pair twice
            total += differ;
            power *= 10;
        }
        return total;
    }
}
