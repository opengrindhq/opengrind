#include <utility>
#include <vector>
using namespace std;

class Solution {
    int rows, cols;
    vector<vector<int>>* grid;

    // Water flows downhill, so climbing uphill from the ocean finds every cell that drains into it.
    vector<vector<bool>> climb(const vector<pair<int, int>>& starts) {
        vector<vector<bool>> reached(rows, vector<bool>(cols, false));
        vector<pair<int, int>> stack;
        for (auto [r, c] : starts) {
            reached[r][c] = true;
            stack.push_back({r, c});
        }
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        while (!stack.empty()) {
            auto [x, y] = stack.back();
            stack.pop_back();
            // A side neighbour not reached yet and at least as high drains into this cell, so it joins the flood.
            vector<pair<int, int>> joined;
            for (int k = 0; k < 4; k++) {
                int nx = x + dr[k], ny = y + dc[k];
                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !reached[nx][ny] &&
                    (*grid)[nx][ny] >= (*grid)[x][y]) {
                    joined.push_back({nx, ny});
                }
            }
            for (auto [jx, jy] : joined) {
                reached[jx][jy] = true;
                stack.push_back({jx, jy});
            }
        }
        return reached;
    }

public:
    vector<vector<int>> pacificAtlantic(vector<vector<int>>& heights) {
        grid = &heights;
        rows = heights.size();
        cols = heights[0].size();
        vector<pair<int, int>> pacific;
        for (int c = 0; c < cols; c++) pacific.push_back({0, c});
        for (int r = 1; r < rows; r++) pacific.push_back({r, 0});
        auto fromPacific = climb(pacific);
        vector<pair<int, int>> atlantic;
        for (int c = 0; c < cols; c++) atlantic.push_back({rows - 1, c});
        for (int r = 0; r < rows - 1; r++) atlantic.push_back({r, cols - 1});
        auto fromAtlantic = climb(atlantic);
        vector<vector<int>> result;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (fromPacific[r][c] && fromAtlantic[r][c]) result.push_back({r, c});
        return result;
    }
};
