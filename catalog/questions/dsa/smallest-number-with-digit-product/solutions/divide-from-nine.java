class Solution {
    public int smallestNumberWithDigitProduct(int n) {
        if (n == 1) return 1;
        int[] digits = new int[32];
        int count = 0;
        for (int d = 9; d >= 2; d--) {
            while (n % d == 0) {
                digits[count++] = d;
                n /= d;
            }
        }
        if (n != 1) return 0;
        Arrays.sort(digits, 0, count);
        long value = 0;
        for (int i = 0; i < count; i++) {
            value = value * 10 + digits[i];
            if (value > Integer.MAX_VALUE) return 0;
        }
        return (int) value;
    }
}
