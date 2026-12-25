#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // A cell is free when it is water and none of its eight neighbours is land.
    bool isFree(const vector<vector<int>>& grid, int r, int c) {
        int rows = grid.size(), cols = grid[0].size();
        if (grid[r][c] == 1) return false;
        for (int dr = -1; dr <= 1; dr++) {
            for (int dc = -1; dc <= 1; dc++) {
                int y = r + dr, x = c + dc;
                if (y >= 0 && y < rows && x >= 0 && x < cols && grid[y][x] == 1) return false;
            }
        }
        return true;
    }

public:
    int largestNewIsland(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (!isFree(grid, r, c)) continue;
                // A fresh walk from every free cell, with no memory shared between walks.
                set<pair<int, int>> seen = {{r, c}};
                vector<pair<int, int>> stack = {{r, c}};
                while (!stack.empty()) {
                    auto [y, x] = stack.back();
                    stack.pop_back();
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dr[k], nx = x + dc[k];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && !seen.count({ny, nx}) && isFree(grid, ny, nx)) {
                            seen.insert({ny, nx});
                            stack.push_back({ny, nx});
                        }
                    }
                }
                best = max(best, (int)seen.size());
            }
        }
        return best;
    }
};
