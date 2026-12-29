#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumVisitedCells(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        // Each row and column keeps pointers that skip past cells already reached, so every cell is found once.
        vector<vector<int>> rowNext(m, vector<int>(n + 1)), colNext(n, vector<int>(m + 1));
        for (auto& r : rowNext) for (int j = 0; j <= n; j++) r[j] = j;
        for (auto& c : colNext) for (int i = 0; i <= m; i++) c[i] = i;

        auto reach = [&](int i, int j) {
            rowNext[i][j] = j + 1;
            colNext[j][i] = i + 1;
        };
        auto find = [](vector<int>& nxt, int x) {
            int root = x;
            while (nxt[root] != root) root = nxt[root];
            while (nxt[x] != root) {
                int following = nxt[x];
                nxt[x] = root;
                x = following;
            }
            return root;
        };

        reach(0, 0);
        queue<tuple<int, int, int>> q;
        q.push({0, 0, 1});
        while (!q.empty()) {
            auto [i, j, cells] = q.front();
            q.pop();
            if (i == m - 1 && j == n - 1) return cells;
            int jump = grid[i][j];
            int farRight = min(n - 1, j + jump);
            int firstRight = find(rowNext[i], j + 1);
            for (int k = firstRight; k <= farRight; k = find(rowNext[i], k + 1)) {
                reach(i, k);
                q.push({i, k, cells + 1});
            }
            int farDown = min(m - 1, i + jump);
            int firstDown = find(colNext[j], i + 1);
            for (int r = firstDown; r <= farDown; r = find(colNext[j], r + 1)) {
                reach(r, j);
                q.push({r, j, cells + 1});
            }
        }
        return -1;
    }
};
