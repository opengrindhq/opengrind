class Solution {
    public boolean reorderedPowerOf2(int n) {
        int[] wanted = digitCounts(n);
        for (int exponent = 0; exponent < 40; exponent++) {
            if (Arrays.equals(digitCounts(1L << exponent), wanted)) return true;
        }
        return false;
    }

    private int[] digitCounts(long value) {
        int[] counts = new int[10];
        while (value > 0) {
            counts[(int) (value % 10)]++;
            value /= 10;
        }
        return counts;
    }
}
