class Solution {
    public String reverseBytes(String x) {
        long value = Long.parseUnsignedLong(x);
        long result = 0;
        for (int i = 0; i < 8; i++) {
            result = (result << 8) | (value & 0xFF);
            value >>>= 8;
        }
        return Long.toUnsignedString(result);
    }
}
