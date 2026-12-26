#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numMagicSquaresInside(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size(), count = 0;
        const vector<int> oneToNine = {1, 2, 3, 4, 5, 6, 7, 8, 9};
        for (int r = 0; r + 3 <= rows; r++) {
            for (int c = 0; c + 3 <= cols; c++) {
                vector<int> cells, lines;
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        cells.push_back(grid[r + i][c + j]);
                sort(cells.begin(), cells.end());
                if (cells != oneToNine) continue;
                // With 1 to 9 each used once, every line of a magic square adds to 15.
                for (int i = 0; i < 3; i++)
                    lines.push_back(grid[r + i][c] + grid[r + i][c + 1] + grid[r + i][c + 2]);
                for (int j = 0; j < 3; j++)
                    lines.push_back(grid[r][c + j] + grid[r + 1][c + j] + grid[r + 2][c + j]);
                lines.push_back(grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2]);
                lines.push_back(grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c]);
                bool magic = true;
                for (int total : lines)
                    if (total != 15) magic = false;
                if (magic) count++;
            }
        }
        return count;
    }
};
