#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubmatrixSum(vector<vector<int>>& mat, long long k) {
        const long long MOD = 1000000007LL;
        long long n = mat.size(), m = mat[0].size();
        vector<pair<long long, long long>> cells;
        long long total = 0;
        for (long long i = 0; i < n; i++) {
            long long rowW = (i + 1) * (n - i);
            for (long long j = 0; j < m; j++) {
                long long w = rowW * (j + 1) * (m - j);
                cells.push_back({w, mat[i][j]});
                total = (total + (w % MOD) * mat[i][j]) % MOD;
            }
        }
        sort(cells.rbegin(), cells.rend());
        long long left = k;
        for (auto &c : cells) {
            if (left == 0) break;
            long long d = min(c.second, left);
            total = ((total - (d * c.first) % MOD) % MOD + MOD) % MOD;
            left -= d;
        }
        return (int)total;
    }
};
