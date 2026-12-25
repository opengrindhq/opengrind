#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<vector<int>>& grid) {
        auto islands = findIslands(grid);
        if (islands.size() != 1) {
            return 0;
        }
        int rows = grid.size(), cols = grid[0].size();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    vector<vector<int>> flipped(grid);
                    flipped[r][c] = 0;
                    islands = findIslands(flipped);
                    if (islands.size() != 1) {  // two or more, or none at all
                        return 1;
                    }
                }
            }
        }
        // The first land cell has at most two land neighbours, so two days always do it.
        return 2;
    }

private:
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
