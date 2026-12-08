class Solution {
    public long swapNibbles(long n) {
        return ((n & 0xF0F0F0F0L) >>> 4) | ((n & 0x0F0F0F0FL) << 4);
    }
}
