#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numMagicSquaresInside(vector<vector<int>>& grid) {
        int rows = grid.size(), cols = grid[0].size(), count = 0;
        for (int r = 0; r + 3 <= rows; r++) {
            for (int c = 0; c + 3 <= cols; c++) {
                vector<int> cells;
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        cells.push_back(grid[r + i][c + j]);
                sort(cells.begin(), cells.end());
                bool distinct = true;
                for (int k = 0; k < 9; k++)
                    if (cells[k] != k + 1) distinct = false;
                if (!distinct) continue;
                bool magic = true;
                for (int i = 0; i < 3; i++) {
                    int rowSum = grid[r + i][c] + grid[r + i][c + 1] + grid[r + i][c + 2];
                    int colSum = grid[r][c + i] + grid[r + 1][c + i] + grid[r + 2][c + i];
                    if (rowSum != 15 || colSum != 15) magic = false;
                }
                int d1 = grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2];
                int d2 = grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c];
                if (d1 != 15 || d2 != 15) magic = false;
                if (magic) count++;
            }
        }
        return count;
    }
};
