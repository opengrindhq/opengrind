#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countKReducibleNumbers(string s, int k) {
        const long long MOD = 1000000007LL;
        int L = (int)s.size();
        // steps[c]: steps a count c needs to reach 1 (1 needs none).
        vector<int> steps(L + 1, 0);
        for (int c = 2; c <= L; c++) {
            int ones = 0;
            for (int x = c; x > 0; x >>= 1) ones += x & 1;
            steps[c] = 1 + steps[ones];
        }
        // Pascal's triangle of binomial coefficients, modulo MOD.
        vector<vector<long long>> C(L + 1, vector<long long>(L + 1, 0));
        for (int i = 0; i <= L; i++) {
            C[i][0] = 1;
            for (int j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
        }
        vector<long long> counts(L + 1, 0);
        int ones = 0;
        for (int i = 0; i < L; i++) {
            if (s[i] == '1') {
                int rest = L - i - 1;
                for (int t = 0; t <= rest; t++) counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD;
                ones++;
            }
        }
        long long ans = 0;
        for (int c = 1; c <= L; c++) {
            if (steps[c] <= k - 1) ans = (ans + counts[c]) % MOD;
        }
        return (int)ans;
    }
};
