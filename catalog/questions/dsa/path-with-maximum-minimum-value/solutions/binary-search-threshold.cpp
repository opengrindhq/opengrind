#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumMinimumPath(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<int> values;
        for (vector<int>& row : grid)
            for (int v : row) values.push_back(v);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());

        const int dx[4] = {1, -1, 0, 0};
        const int dy[4] = {0, 0, 1, -1};
        // The cells reached from the top-left through cells of at least score. It stops at the corner.
        auto searchFrom = [&](int score) {
            vector<vector<bool>> reached(m, vector<bool>(n, false));
            if (grid[0][0] < score) return reached;
            queue<pair<int, int>> waiting;
            reached[0][0] = true;
            waiting.push(make_pair(0, 0));
            while (!waiting.empty()) {
                pair<int, int> cell = waiting.front();
                waiting.pop();
                int i = cell.first, j = cell.second;
                if (i == m - 1 && j == n - 1) break;
                for (int d = 0; d < 4; d++) {
                    int x = i + dx[d], y = j + dy[d];
                    if (x >= 0 && x < m && y >= 0 && y < n && !reached[x][y] && grid[x][y] >= score) {
                        reached[x][y] = true;
                        waiting.push(make_pair(x, y));
                    }
                }
            }
            return reached;
        };

        int lo = 0, hi = (int)values.size() - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;  // rounds up, so lo = mid always moves lo
            int score = values[mid];
            vector<vector<bool>> reached = searchFrom(score);
            if (reached[m - 1][n - 1]) lo = mid;  // every lower score works too
            else hi = mid - 1;                    // every higher score fails too
        }
        return values[lo];
    }
};
