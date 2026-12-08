#include <algorithm>
using namespace std;

class Solution {
public:
    long long ones(long long n, int bit) {
        long long period = 1LL << (bit + 1);
        long long half = 1LL << bit;
        long long full = (n + 1) / period;
        long long rem = (n + 1) % period;
        return full * half + max(0LL, rem - half);
    }

    int xorSum(int a, int b, int c, int d) {
        const long long MOD = 1000000007LL;
        long long lenA = b - a + 1;
        long long lenC = d - c + 1;
        long long total = 0;
        for (int bit = 0; bit < 13; bit++) {
            long long aOnes = ones(b, bit) - ones(a - 1, bit);
            long long cOnes = ones(d, bit) - ones(c - 1, bit);
            long long differ = aOnes * (lenC - cOnes) + (lenA - aOnes) * cOnes;
            total += differ << bit;
        }
        return (int)(total % MOD);
    }
};
