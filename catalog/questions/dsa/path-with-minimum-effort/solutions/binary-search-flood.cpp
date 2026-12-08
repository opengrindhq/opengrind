#include <algorithm>
#include <cstdlib>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumEffortPath(vector<vector<int>>& heights) {
        int rows = heights.size(), cols = heights[0].size();
        int highest = heights[0][0], lowest = heights[0][0];
        for (const auto& row : heights) {
            for (int h : row) {
                highest = max(highest, h);
                lowest = min(lowest, h);
            }
        }
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        auto reachable = [&](int limit) {
            vector<vector<bool>> seen(rows, vector<bool>(cols, false));
            queue<pair<int, int>> frontier;
            seen[0][0] = true;
            frontier.push({0, 0});
            while (!frontier.empty()) {
                auto [r, c] = frontier.front();
                frontier.pop();
                if (r == rows - 1 && c == cols - 1) {
                    return true;
                }
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]
                        && abs(heights[nr][nc] - heights[r][c]) <= limit) {
                        seen[nr][nc] = true;
                        frontier.push({nr, nc});
                    }
                }
            }
            return false;
        };
        int low = 0, high = highest - lowest;
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (reachable(mid)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }
};
