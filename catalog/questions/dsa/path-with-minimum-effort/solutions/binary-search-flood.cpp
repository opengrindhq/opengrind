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
        // Marks the cells found from the top-left over steps of at most limit. It stops at the corner.
        auto flood = [&](int limit) {
            vector<vector<bool>> reached(rows, vector<bool>(cols, false));
            queue<pair<int, int>> cells;
            reached[0][0] = true;
            cells.push({0, 0});
            while (!cells.empty()) {
                auto [r, c] = cells.front();
                cells.pop();
                if (r == rows - 1 && c == cols - 1) {
                    break;
                }
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !reached[nr][nc]) {
                        int step = abs(heights[nr][nc] - heights[r][c]);
                        if (step <= limit) {
                            reached[nr][nc] = true;
                            cells.push({nr, nc});
                        }
                    }
                }
            }
            return reached;
        };
        int low = 0, high = highest - lowest;  // no step is bigger
        while (low < high) {
            int mid = low + (high - low) / 2;
            auto reached = flood(mid);
            if (reached[rows - 1][cols - 1]) {
                high = mid;  // every bigger limit works too
            } else {
                low = mid + 1;  // every smaller limit fails too
            }
        }
        return low;
    }
};
