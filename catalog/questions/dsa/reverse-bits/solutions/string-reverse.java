class Solution {
    public long reverseBits(long n) {
        // n as 32 binary digits, leading zeros kept, highest bit first
        String bits = String.format("%32s", Long.toBinaryString(n)).replace(' ', '0');
        String flipped = new StringBuilder(bits).reverse().toString();  // the same digits in the opposite order
        long result = Long.parseLong(flipped, 2);
        return result;
    }
}
