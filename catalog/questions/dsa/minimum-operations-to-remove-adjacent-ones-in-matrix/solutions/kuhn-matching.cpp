#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<vector<int>>& grid) {
        rows = grid.size();
        cols = grid[0].size();
        match.assign(rows * cols, -1);
        int dominoes = 0;
        for (int row = 0; row < rows; row++)
            for (int col = 0; col < cols; col++)
                if (grid[row][col] == 1 && (row + col) % 2 == 0 && takeTurn(grid, row * cols + col)) dominoes++;
        return dominoes;
    }

private:
    int rows, cols;
    // match[light] is the dark cell that shares a domino with this light cell, or -1.
    vector<int> match;

    bool takeTurn(vector<vector<int>>& grid, int newcomer) {
        vector<bool> seen(rows * cols, false);
        bool placed = tryCell(grid, newcomer, seen);
        return placed;
    }

    // Can this dark cell get a domino, moving the dominoes of other dark cells if needed?
    bool tryCell(vector<vector<int>>& grid, int dark, vector<bool>& seen) {
        int r = dark / cols, c = dark % cols;
        int dr[] = {1, -1, 0, 0}, dc[] = {0, 0, 1, -1};
        for (int k = 0; k < 4; k++) {
            int nr = r + dr[k], nc = c + dc[k];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] != 1) continue;
            int light = nr * cols + nc;
            if (seen[light]) continue;
            seen[light] = true;
            int holder = match[light];
            if (holder == -1 || tryCell(grid, holder, seen)) {
                match[light] = dark;
                return true;
            }
        }
        return false;
    }
};
