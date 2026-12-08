class Solution {
public:
    int countPrimeSetBits(int left, int right) {
        // Bit k is set when k is a prime number. Every number here has at most 19 set bits.
        const int primeBits = (1 << 2) | (1 << 3) | (1 << 5) | (1 << 7) | (1 << 11) | (1 << 13) | (1 << 17) | (1 << 19);
        int count = 0;
        for (int x = left; x <= right; x++) {
            if ((primeBits >> __builtin_popcount(x)) & 1) count++;
        }
        return count;
    }
};
