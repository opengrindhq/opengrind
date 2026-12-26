class Solution {
public:
    int countPrimeSetBits(int left, int right) {
        // Bit k of primeBits is 1 when k is prime. Every number here has at most 19 ones.
        const int primeBits = (1 << 2) | (1 << 3) | (1 << 5) | (1 << 7) | (1 << 11) | (1 << 13) | (1 << 17) | (1 << 19);
        int count = 0;
        for (int x = left; x <= right; x++) {
            int ones = __builtin_popcount(x);
            if ((primeBits >> ones) & 1) count++;
        }
        return count;
    }
};
