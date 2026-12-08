class Solution {
public:
    long long reverseBits(long long n) {
        unsigned long long x = (unsigned long long)n;
        x = ((x >> 1) & 0x55555555ULL) | ((x & 0x55555555ULL) << 1);
        x = ((x >> 2) & 0x33333333ULL) | ((x & 0x33333333ULL) << 2);
        x = ((x >> 4) & 0x0F0F0F0FULL) | ((x & 0x0F0F0F0FULL) << 4);
        x = ((x >> 8) & 0x00FF00FFULL) | ((x & 0x00FF00FFULL) << 8);
        x = ((x >> 16) & 0x0000FFFFULL) | ((x & 0x0000FFFFULL) << 16);
        return (long long)x;
    }
};
