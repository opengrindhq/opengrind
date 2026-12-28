class Solution {
    public long countGroups(int[] nums) {
        long[] counts = new long[3];
        for (int value : nums) {
            int remainder = value % 3;
            counts[remainder]++;
        }
        long c0 = counts[0], c1 = counts[1], c2 = counts[2];
        // p for a pair, t for a triple. The digits are the remainders in it.
        long p00 = c0 * (c0 - 1) / 2;
        long p12 = c1 * c2;
        long t000 = c0 * (c0 - 1) * (c0 - 2) / 6;
        long t111 = c1 * (c1 - 1) * (c1 - 2) / 6;
        long t222 = c2 * (c2 - 1) * (c2 - 2) / 6;
        long t012 = c0 * c1 * c2;
        long total = p00 + p12 + t000 + t111 + t222 + t012;
        return total;
    }
}
