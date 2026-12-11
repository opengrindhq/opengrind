#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestNewIsland(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<char>> free_(rows, vector<char>(cols, 0));
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                free_[r][c] = grid[r][c] == 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != 1) continue;
                for (int y = max(0, r - 1); y < min(rows, r + 2); y++)
                    for (int x = max(0, c - 1); x < min(cols, c + 2); x++)
                        free_[y][x] = 0;
            }
        }
        const int dr[] = {-1, 1, 0, 0};
        const int dc[] = {0, 0, -1, 1};
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (!free_[r][c]) continue;
                free_[r][c] = 0;
                vector<pair<int, int>> stack = {{r, c}};
                int size = 0;
                while (!stack.empty()) {
                    auto [y, x] = stack.back();
                    stack.pop_back();
                    size++;
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dr[k], nx = x + dc[k];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && free_[ny][nx]) {
                            free_[ny][nx] = 0;
                            stack.push_back({ny, nx});
                        }
                    }
                }
                best = max(best, size);
            }
        }
        return best;
    }
};
