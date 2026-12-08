#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwitchingPathSum(vector<vector<int>>& grid1, vector<vector<int>>& grid2, int switch_cost) {
        const long long INF = 1LL << 62;
        int rows = grid1.size(), cols = grid1[0].size();
        vector<long long> prev0(cols, INF), prev1(cols, INF), cur0(cols, INF), cur1(cols, INF);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                long long h0, h1;
                if (r == 0 && c == 0) {
                    h0 = grid1[0][0];
                    h1 = INF;
                } else {
                    long long up0 = r > 0 ? prev0[c] : INF;
                    long long up1 = r > 0 ? prev1[c] : INF;
                    long long left0 = c > 0 ? cur0[c - 1] : INF;
                    long long left1 = c > 0 ? cur1[c - 1] : INF;
                    h0 = min(up0, left0) + grid1[r][c];
                    h1 = min(up1, left1) + grid2[r][c];
                }
                cur0[c] = min(h0, h1 + switch_cost);
                cur1[c] = min(h1, h0 + switch_cost);
            }
            swap(prev0, cur0);
            swap(prev1, cur1);
        }
        return (int)min(prev0[cols - 1], prev1[cols - 1]);
    }
};
