#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<int> match(rows * cols, -1);
        int pairs = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (grid[r][c] == 1 && (r + c) % 2 == 0) {
                    vector<bool> seen(rows * cols, false);
                    if (tryCell(grid, match, seen, r * cols + c)) pairs++;
                }
        return pairs;
    }

private:
    bool tryCell(vector<vector<int>>& grid, vector<int>& match, vector<bool>& seen, int cell) {
        int rows = grid.size(), cols = grid[0].size();
        int r = cell / cols, c = cell % cols;
        int dr[] = {1, -1, 0, 0}, dc[] = {0, 0, 1, -1};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] != 1) continue;
            int nb = nr * cols + nc;
            if (seen[nb]) continue;
            seen[nb] = true;
            if (match[nb] == -1 || tryCell(grid, match, seen, match[nb])) {
                match[nb] = cell;
                return true;
            }
        }
        return false;
    }
};
