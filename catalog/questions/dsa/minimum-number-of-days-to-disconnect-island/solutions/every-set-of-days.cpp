#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<vector<int>>& grid) {
        vector<pair<int, int>> land;
        for (int r = 0; r < (int)grid.size(); r++) {
            for (int c = 0; c < (int)grid[0].size(); c++) {
                if (grid[r][c] == 1) {
                    land.push_back({r, c});
                }
            }
        }
        for (int days = 0; days <= (int)land.size(); days++) {
            vector<pair<int, int>> picked;
            if (tryDays(grid, land, days, 0, picked)) {
                return days;
            }
        }
        return land.size();
    }

private:
    // Try every set of `days` land cells that starts with the ones already picked.
    static bool tryDays(const vector<vector<int>>& grid, const vector<pair<int, int>>& land, int days, int start,
                        vector<pair<int, int>>& picked) {
        if ((int)picked.size() == days) {
            vector<vector<int>> flipped(grid);
            for (auto [r, c] : picked) {
                flipped[r][c] = 0;
            }
            auto islands = findIslands(flipped);
            return islands.size() != 1;
        }
        for (int i = start; i < (int)land.size(); i++) {
            picked.push_back(land[i]);
            if (tryDays(grid, land, days, i + 1, picked)) {
                return true;
            }
            picked.pop_back();
        }
        return false;
    }

    static vector<vector<pair<int, int>>> findIslands(const vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        vector<vector<pair<int, int>>> islands;  // the cells of each island
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1 && !seen[r][c]) {
                    seen[r][c] = true;
                    vector<pair<int, int>> cells = {{r, c}};
                    for (size_t i = 0; i < cells.size(); i++) {  // the list grows as the walk finds new cells
                        auto [y, x] = cells[i];
                        for (int k = 0; k < 4; k++) {
                            int ny = y + dr[k], nx = x + dc[k];
                            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == 1 && !seen[ny][nx]) {
                                seen[ny][nx] = true;
                                cells.push_back({ny, nx});
                            }
                        }
                    }
                    islands.push_back(cells);
                }
            }
        }
        return islands;
    }
};
