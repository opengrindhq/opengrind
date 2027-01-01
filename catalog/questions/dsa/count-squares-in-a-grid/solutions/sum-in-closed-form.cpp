#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSquares(vector<vector<int>>& sizes) {
        const long long MOD = 1000000007LL;
        const long long INV6 = 166666668LL;  // 6 * INV6 leaves 1 when divided by MOD
        vector<int> answers;
        for (auto& size : sizes) {
            long long n = size[0], m = size[1];
            long long shorter = min(n, m);
            long long full = n * m % MOD * shorter % MOD;
            long long lines = shorter * (shorter - 1) / 2 % MOD;
            long long taken = (n + m) % MOD * lines % MOD;
            long long corners = (shorter - 1) * shorter % MOD * ((2 * shorter - 1) % MOD) % MOD * INV6 % MOD;
            long long total = (full - taken + corners + MOD) % MOD;
            answers.push_back((int)total);
        }
        return answers;
    }
};
