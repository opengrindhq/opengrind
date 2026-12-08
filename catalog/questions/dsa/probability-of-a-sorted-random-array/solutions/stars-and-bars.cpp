#include <vector>
using namespace std;

class Solution {
public:
    static long long power(long long base, long long exp) {
        const long long MOD = 1000000007LL;
        long long result = 1;
        base %= MOD;
        while (exp > 0) {
            if (exp & 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

    vector<int> sortedChances(vector<int>& nValues, vector<int>& mValues) {
        const long long MOD = 1000000007LL;
        vector<int> answers;
        for (size_t t = 0; t < nValues.size(); t++) {
            long long n = nValues[t], m = mValues[t];
            long long ways = 1;
            for (long long i = 1; i <= n; i++) {
                ways = ways * ((m - 1 + i) % MOD) % MOD * power(i, MOD - 2) % MOD;
            }
            long long total = power(m, n);
            answers.push_back((int)(ways * power(total, MOD - 2) % MOD));
        }
        return answers;
    }
};
