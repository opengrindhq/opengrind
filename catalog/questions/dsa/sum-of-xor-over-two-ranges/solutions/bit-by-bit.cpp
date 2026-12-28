#include <algorithm>
using namespace std;

class Solution {
public:
    // How many numbers in 0..n have a 1 in this place. The digit repeats in groups: place zeros, then place ones.
    // Each whole group holds place ones. In the numbers left over, the first place of them are zeros.
    long long ones(long long n, long long place) {
        return (n + 1) / (2 * place) * place + max(0LL, (n + 1) % (2 * place) - place);
    }

    int xorSum(int a, int b, int c, int d) {
        const long long MOD = 1000000007LL;
        long long lenA = b - a + 1;
        long long lenC = d - c + 1;
        long long total = 0;
        // 5000 < 8192 = 2^13, so bits 0 to 12 are enough.
        for (int bit = 0; bit < 13; bit++) {
            long long place = 1LL << bit;
            long long aOnes = ones(b, place) - ones(a - 1, place);
            long long aZeros = lenA - aOnes;
            long long cOnes = ones(d, place) - ones(c - 1, place);
            long long cZeros = lenC - cOnes;
            // A pair differs here when one number has a 1 and the other has a 0.
            long long differ = aOnes * cZeros + aZeros * cOnes;
            long long added = differ * place;
            total += added;
        }
        return (int)(total % MOD);
    }
};
