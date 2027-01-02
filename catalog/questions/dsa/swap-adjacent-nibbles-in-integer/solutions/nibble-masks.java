class Solution {
    public long swapNibbles(long n) {
        long left = n & 0xF0F0F0F0L;  // the left digit of each pair, every other digit cleared to 0
        long leftMoved = left >>> 4;
        long right = n & 0x0F0F0F0FL;  // the right digit of each pair, every other digit cleared to 0
        long rightMoved = right << 4;
        long result = leftMoved | rightMoved;
        return result;
    }
}
