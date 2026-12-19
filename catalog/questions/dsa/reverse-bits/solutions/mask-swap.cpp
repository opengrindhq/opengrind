class Solution {
public:
    long long reverseBits(long long n) {
        // n is at most 2^32 - 1, so it is never negative and every value below fits in a long long.
        n = ((n >> 1) & 0x55555555LL) | ((n & 0x55555555LL) << 1);
        n = ((n >> 2) & 0x33333333LL) | ((n & 0x33333333LL) << 2);
        n = ((n >> 4) & 0x0F0F0F0FLL) | ((n & 0x0F0F0F0FLL) << 4);
        n = ((n >> 8) & 0x00FF00FFLL) | ((n & 0x00FF00FFLL) << 8);
        n = ((n >> 16) & 0x0000FFFFLL) | ((n & 0x0000FFFFLL) << 16);
        return n;
    }
};
