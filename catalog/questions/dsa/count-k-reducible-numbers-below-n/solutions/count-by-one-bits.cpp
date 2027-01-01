#include <string>
#include <vector>
using namespace std;

class Solution {
    static int countOnes(int x) {
        int found = 0;
        for (; x > 0; x >>= 1) found += x & 1;
        return found;
    }

public:
    int countKReducibleNumbers(string s, int k) {
        const long long MOD = 1000000007LL;
        int L = (int)s.size();
        int budget = k - 1;  // a number above 1 spends one step becoming its count of 1 bits
        // steps[c]: steps a count c needs to reach 1 (1 needs none).
        vector<int> steps(L + 1, 0);
        for (int c = 2; c <= L; c++) {
            int after = countOnes(c);
            steps[c] = 1 + steps[after];
        }
        // C[i][j]: ways to fill i free places with exactly j ones, modulo MOD (binomial coefficients).
        vector<vector<long long>> C(L + 1, vector<long long>(L + 1, 0));
        for (int i = 0; i <= L; i++) {
            C[i][0] = 1;
            for (int j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
        }
        // counts[c]: numbers below n with exactly c ones. Where s has a 1, put a 0 there and let the places after it be free.
        vector<long long> counts(L + 1, 0);
        int ones = 0;  // ones in the digits of s kept so far
        for (int place = 0; place < L; place++) {
            char digit = s[place];
            int rest = L - place - 1;
            if (digit == '1') {
                for (int t = 0; t <= rest; t++) counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD;
                ones++;
            }
        }
        long long total = 0;
        for (int row = 1; row <= L; row++) {  // every number with this many ones shares one fate
            if (steps[row] <= budget) total = (total + counts[row]) % MOD;
        }
        return (int)total;
    }
};
