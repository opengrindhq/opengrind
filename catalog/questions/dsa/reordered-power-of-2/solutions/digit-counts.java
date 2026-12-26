class Solution {
    public boolean reorderedPowerOf2(int n) {
        int[] wanted = digitCounts(n);
        for (int exponent = 0; exponent < 40; exponent++) {
            long power = 1L << exponent;
            int[] counts = digitCounts(power);
            if (Arrays.equals(counts, wanted)) return true;
        }
        return false;
    }

    private int[] digitCounts(long value) {
        int[] counts = new int[10];
        while (value > 0) {
            int digit = (int) (value % 10);
            counts[digit]++;
            value /= 10;
        }
        return counts;
    }
}
