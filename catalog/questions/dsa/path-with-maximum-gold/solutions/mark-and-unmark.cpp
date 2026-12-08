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
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] > 0) {
                    answer = max(answer, bestFrom(grid, r, c));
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
    int bestFrom(vector<vector<int>>& grid, int r, int c) {
        visited[r][c] = true;
        int best = 0;
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !visited[nr][nc]) {
                best = max(best, bestFrom(grid, nr, nc));
            }
        }
        visited[r][c] = false;
        return grid[r][c] + best;
    }
};
