class Solution {
public:
    long long reverseBits(long long n) {
        long long result = 0;
        for (int i = 0; i < 32; i++) {
            long long low = n & 1;  // the lowest bit of what is left of n
            result = (result << 1) | low;
            n >>= 1;
        }
        return result;
    }
};
