class Solution {
    public long reverseBits(long n) {
        n = ((n >>> 1) & 0x55555555L) | ((n & 0x55555555L) << 1);
        n = ((n >>> 2) & 0x33333333L) | ((n & 0x33333333L) << 2);
        n = ((n >>> 4) & 0x0F0F0F0FL) | ((n & 0x0F0F0F0FL) << 4);
        n = ((n >>> 8) & 0x00FF00FFL) | ((n & 0x00FF00FFL) << 8);
        n = ((n >>> 16) & 0x0000FFFFL) | ((n & 0x0000FFFFL) << 16);
        return n;
    }
}
