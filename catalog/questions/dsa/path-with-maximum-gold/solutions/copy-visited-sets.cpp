#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaximumGold(vector<vector<int>>& grid) {
        rows = grid.size();
        cols = grid[0].size();
        int answer = 0;
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (grid[row][col] > 0) {
                    int total = bestFrom(grid, row, col, grid[row][col], {row * cols + col});
                    int before = answer;
                    answer = max(before, total);
                }
            }
        }
        return answer;
    }

private:
    int rows = 0, cols = 0;

    // The most gold a walk can collect from (r, c) onward, given the cells already used.
    // A cell is kept in the set as one number, r * cols + c.
    int bestFrom(vector<vector<int>>& grid, int r, int c, int gold, const set<int>& seen) {
        int best = 0;
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !seen.count(nr * cols + nc)) {
                set<int> copy = seen;
                copy.insert(nr * cols + nc);
                best = max(best, bestFrom(grid, nr, nc, grid[nr][nc], copy));
            }
        }
        return gold + best;
    }
};
