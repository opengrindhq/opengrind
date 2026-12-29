#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<pair<long long, long long>> countBlocks(vector<vector<int>>& mat) {
        long long n = mat.size(), m = mat[0].size();
        vector<pair<long long, long long>> cells;
        for (long long i = 0; i < n; i++) {
            for (long long j = 0; j < m; j++) {
                long long starts = (i + 1) * (j + 1);  // cells that can be a block's top-left corner
                long long ends = (n - i) * (m - j);    // cells that can be its bottom-right corner
                long long blocks = starts * ends;      // blocks that hold this cell
                cells.push_back({blocks, mat[i][j]});
            }
        }
        return cells;
    }

public:
    int minSubmatrixSum(vector<vector<int>>& mat, long long k) {
        const long long MOD = 1000000007LL;
        vector<pair<long long, long long>> cells = countBlocks(mat);
        long long total = 0;
        for (auto &[w, v] : cells) {
            long long share = (w % MOD) * v;
            total = (total + share) % MOD;
        }
        sort(cells.rbegin(), cells.rend());
        long long left = k;
        for (auto &[w, v] : cells) {
            if (left == 0) break;
            long long d = min(v, left);
            left -= d;
            long long saved = d * w;
            total = ((total - saved % MOD) % MOD + MOD) % MOD;
        }
        return (int)total;
    }
};
