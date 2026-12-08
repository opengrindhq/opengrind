#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfStableArrays(int zero, int one, int limit) {
        const long long MOD = 1000000007LL;
        vector<vector<long long>> end0(zero + 1, vector<long long>(one + 1, 0));
        vector<vector<long long>> end1(zero + 1, vector<long long>(one + 1, 0));
        vector<vector<long long>> col1(zero + 1, vector<long long>(one + 1, 0));
        vector<vector<long long>> row0(zero + 1, vector<long long>(one + 1, 0));
        for (int i = 0; i <= zero; i++) {
            for (int j = 0; j <= one; j++) {
                if (i > 0) {
                    int back = min(i, limit);
                    long long s = col1[i - 1][j] - (i - back - 1 >= 0 ? col1[i - back - 1][j] : 0);
                    if (j == 0 && i <= limit) s += 1;
                    end0[i][j] = ((s % MOD) + MOD) % MOD;
                }
                if (j > 0) {
                    int back = min(j, limit);
                    long long s = row0[i][j - 1] - (j - back - 1 >= 0 ? row0[i][j - back - 1] : 0);
                    if (i == 0 && j <= limit) s += 1;
                    end1[i][j] = ((s % MOD) + MOD) % MOD;
                }
                col1[i][j] = ((i > 0 ? col1[i - 1][j] : 0) + end1[i][j]) % MOD;
                row0[i][j] = ((j > 0 ? row0[i][j - 1] : 0) + end0[i][j]) % MOD;
            }
        }
        return (int)((end0[zero][one] + end1[zero][one]) % MOD);
    }
};
