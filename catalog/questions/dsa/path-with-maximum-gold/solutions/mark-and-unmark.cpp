#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaximumGold(vector<vector<int>>& grid) {
        rows = grid.size();
        cols = grid[0].size();
        visited.assign(rows, vector<bool>(cols, false));
        int answer = 0;
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (grid[row][col] > 0) {
                    int total = bestFrom(grid, row, col, grid[row][col]);
                    answer = max(answer, total);
                }
            }
        }
        return answer;
    }

private:
    int rows = 0, cols = 0;
    vector<vector<bool>> visited;

    // The most gold a walk can collect from (r, c) onward. The cell is marked while its branch
    // is explored, then unmarked so other routes can use it.
    int bestFrom(vector<vector<int>>& grid, int r, int c, int gold) {
        visited[r][c] = true;
        int best = 0;
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !visited[nr][nc]) {
                best = max(best, bestFrom(grid, nr, nc, grid[nr][nc]));
            }
        }
        visited[r][c] = false;
        return gold + best;
    }
};
