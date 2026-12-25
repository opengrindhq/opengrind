class Solution {
    public long[] convertDecimal(String integerPart, String fractionalPart) {
        long top = Long.parseLong(integerPart) * 100000000L + Long.parseLong(fractionalPart);
        long bottom = 100000000L;
        long factor = top;
        long other = bottom;
        while (other != 0) {
            long leftover = factor % other;
            factor = other;
            other = leftover;
        }
        return new long[] {top / factor, bottom / factor};
    }
}
