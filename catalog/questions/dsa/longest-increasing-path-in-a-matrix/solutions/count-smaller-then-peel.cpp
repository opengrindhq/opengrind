#include <queue>
#include <utility>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestIncreasingPath(vector<vector<int>>& matrix) {
        int m = matrix.size(), n = matrix[0].size();
        const int di[4] = {1, -1, 0, 0};
        const int dj[4] = {0, 0, 1, -1};
        // pending[i][j] counts the smaller neighbours that are not yet done with cell (i, j).
        vector<vector<int>> pending(m, vector<int>(n, 0));
        // length[i][j] is the longest path that ends at (i, j), counting the cell itself.
        vector<vector<int>> length(m, vector<int>(n, 1));
        std::queue<pair<int, int>> queue;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++) {
                for (int d = 0; d < 4; d++) {
                    int a = i + di[d], b = j + dj[d];
                    if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] < matrix[i][j]) pending[i][j]++;
                }
                if (pending[i][j] == 0) queue.push({i, j});
            }
        int best = 1;
        while (!queue.empty()) {
            int i = queue.front().first, j = queue.front().second;
            queue.pop();
            best = max(best, length[i][j]);
            vector<pair<int, int>> larger;
            for (int d = 0; d < 4; d++) {
                int a = i + di[d], b = j + dj[d];
                if (a >= 0 && a < m && b >= 0 && b < n && matrix[a][b] > matrix[i][j]) larger.push_back({a, b});
            }
            int offer = length[i][j] + 1;
            for (auto [a, b] : larger) {
                int had = length[a][b];
                length[a][b] = max(had, offer);
                pending[a][b]--;
                if (pending[a][b] == 0) queue.push({a, b});
            }
        }
        return best;
    }
};
