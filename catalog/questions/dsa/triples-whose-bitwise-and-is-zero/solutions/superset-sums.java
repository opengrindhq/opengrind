class Solution {
    public int countTriplets(int[] nums) {
        final int bits = 16;
        final int size = 1 << bits;
        // supersets[m] ends up as how many values contain every bit of the mask m.
        long[] supersets = new long[size];
        for (int x : nums) supersets[x]++;
        for (int bit = 0; bit < bits; bit++) {
            for (int mask = 0; mask < size; mask++) {
                if (((mask >> bit) & 1) == 0) supersets[mask] += supersets[mask | (1 << bit)];
            }
        }
        long total = 0;
        for (int mask = 0; mask < size; mask++) {
            long c = supersets[mask];
            long term = c * c * c;
            total += Integer.bitCount(mask) % 2 == 1 ? -term : term;
        }
        return (int) total;
    }
}
