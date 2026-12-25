#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> rotateTheBox(vector<vector<char>>& boxGrid) {
        int m = boxGrid.size(), n = boxGrid[0].size();
        // Clockwise turn: the cell at row r, column c moves to row c, column m - 1 - r.
        vector<vector<char>> grid(n, vector<char>(m));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                grid[i][j] = boxGrid[m - 1 - j][i];
            }
        }
        bool moved = true;
        while (moved) {
            moved = false;
            // Sweep from the bottom up, so a stone that just fell is not moved again in the same sweep.
            for (int i = n - 2; i >= 0; i--) {
                for (int j = 0; j < m; j++) {
                    if (grid[i][j] == '#' && grid[i + 1][j] == '.') {
                        grid[i][j] = '.';
                        grid[i + 1][j] = '#';
                        moved = true;
                    }
                }
            }
        }
        return grid;
    }
};
