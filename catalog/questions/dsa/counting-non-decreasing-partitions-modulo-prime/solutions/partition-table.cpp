#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int countPartitions(int n, int k) {
        const long long MOD = 1000000007LL;
        vector<vector<long long>> table(n + 1, vector<long long>(k + 1, 0));
        table[0][0] = 1;
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= min(i, k); j++) {
                table[i][j] = (table[i - 1][j - 1] + table[i - j][j]) % MOD;
            }
        }
        return (int)table[n][k];
    }
};
