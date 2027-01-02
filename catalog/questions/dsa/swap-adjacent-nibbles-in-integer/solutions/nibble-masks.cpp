class Solution {
public:
    long long swapNibbles(long long n) {
        long long left = n & 0xF0F0F0F0LL;  // the left digit of each pair, every other digit cleared to 0
        long long leftMoved = left >> 4;
        long long right = n & 0x0F0F0F0FLL;  // the right digit of each pair, every other digit cleared to 0
        long long rightMoved = right << 4;
        long long result = leftMoved | rightMoved;
        return result;
    }
};
