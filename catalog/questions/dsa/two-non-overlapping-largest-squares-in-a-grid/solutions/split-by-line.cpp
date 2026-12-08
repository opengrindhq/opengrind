#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int splitBest(const vector<vector<int>>& br, const vector<vector<int>>& tl) {
        int n = br.size();
        vector<int> top(n + 1, 0), bottom(n + 1, 0);
        for (int r = 1; r <= n; r++) {
            int mx = 0;
            for (int v : br[r - 1]) mx = max(mx, v);
            top[r] = max(top[r - 1], mx);
        }
        for (int r = n - 1; r >= 0; r--) {
            int mx = 0;
            for (int v : tl[r]) mx = max(mx, v);
            bottom[r] = max(bottom[r + 1], mx);
        }
        int best = 0;
        for (int r = 1; r < n; r++) best = max(best, min(top[r], bottom[r]));
        return best;
    }

    int largestSquarePair(vector<vector<bool>>& grid) {
        int n = grid.size(), m = grid[0].size();
        vector<vector<int>> br(n, vector<int>(m, 0)), tl(n, vector<int>(m, 0));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                if (grid[i][j]) {
                    int up = i > 0 ? br[i - 1][j] : 0;
                    int left = j > 0 ? br[i][j - 1] : 0;
                    int diag = i > 0 && j > 0 ? br[i - 1][j - 1] : 0;
                    br[i][j] = min(up, min(left, diag)) + 1;
                }
        for (int i = n - 1; i >= 0; i--)
            for (int j = m - 1; j >= 0; j--)
                if (grid[i][j]) {
                    int down = i + 1 < n ? tl[i + 1][j] : 0;
                    int right = j + 1 < m ? tl[i][j + 1] : 0;
                    int diag = i + 1 < n && j + 1 < m ? tl[i + 1][j + 1] : 0;
                    tl[i][j] = min(down, min(right, diag)) + 1;
                }
        vector<vector<int>> brT(m, vector<int>(n, 0)), tlT(m, vector<int>(n, 0));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                brT[j][i] = br[i][j];
                tlT[j][i] = tl[i][j];
            }
        return max(splitBest(br, tl), splitBest(brT, tlT));
    }
};
