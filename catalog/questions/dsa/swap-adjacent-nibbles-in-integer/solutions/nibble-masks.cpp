class Solution {
public:
    long long swapNibbles(long long n) {
        return ((n & 0xF0F0F0F0LL) >> 4) | ((n & 0x0F0F0F0FLL) << 4);
    }
};
