#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSquares(vector<vector<int>>& sizes) {
        const long long MOD = 1000000007LL, INV6 = 166666668LL;
        vector<int> answers;
        for (auto& p : sizes) {
            long long a = p[0], b = p[1];
            long long s = min(a, b);
            long long ones = (s * (s - 1) / 2) % MOD;
            long long squares = (s - 1) % MOD * (s % MOD) % MOD * ((2 * s - 1) % MOD) % MOD * INV6 % MOD;
            long long term1 = s % MOD * (a % MOD) % MOD * (b % MOD) % MOD;
            long long term2 = (a + b) % MOD * ones % MOD;
            long long total = ((term1 - term2 + squares) % MOD + MOD) % MOD;
            answers.push_back((int)total);
        }
        return answers;
    }
};
