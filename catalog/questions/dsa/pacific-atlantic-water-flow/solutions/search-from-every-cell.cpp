#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pacificAtlantic(vector<vector<int>>& heights) {
        int rows = heights.size(), cols = heights[0].size();
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        vector<vector<int>> result;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                // Search downhill from this one cell, starting from nothing each time.
                vector<vector<bool>> reached(rows, vector<bool>(cols, false));
                reached[r][c] = true;
                vector<pair<int, int>> stack = {{r, c}};
                while (!stack.empty()) {
                    auto [x, y] = stack.back();
                    stack.pop_back();
                    // A side neighbour not reached yet and not higher takes this cell's water.
                    vector<pair<int, int>> joined;
                    for (int k = 0; k < 4; k++) {
                        int nx = x + dr[k], ny = y + dc[k];
                        if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !reached[nx][ny] &&
                            heights[nx][ny] <= heights[x][y]) {
                            joined.push_back({nx, ny});
                        }
                    }
                    for (auto [jx, jy] : joined) {
                        reached[jx][jy] = true;
                        stack.push_back({jx, jy});
                    }
                }
                bool toPacific = false, toAtlantic = false;
                for (int x = 0; x < rows; x++) {
                    for (int y = 0; y < cols; y++) {
                        if (!reached[x][y]) continue;
                        if (x == 0 || y == 0) toPacific = true;
                        if (x == rows - 1 || y == cols - 1) toAtlantic = true;
                    }
                }
                if (toPacific && toAtlantic) result.push_back({r, c});
            }
        }
        return result;
    }
};
