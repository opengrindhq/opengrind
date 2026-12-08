class Solution {
    public long[] convertDecimal(String integerPart, String fractionalPart) {
        long num = Long.parseLong(integerPart) * 100000000L + Long.parseLong(fractionalPart);
        long den = 100000000L;
        long a = num;
        long b = den;
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return new long[] {num / a, den / a};
    }
}
