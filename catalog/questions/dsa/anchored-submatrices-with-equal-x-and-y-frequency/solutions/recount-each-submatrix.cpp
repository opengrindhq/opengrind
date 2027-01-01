#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSubmatrices(vector<vector<char>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        int total = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int x = 0, y = 0;
                // Recount every cell of the submatrix from the corner down to (r, c).
                for (int i = 0; i <= r; i++) {
                    for (int j = 0; j <= c; j++) {
                        if (grid[i][j] == 'X') x++;
                        else if (grid[i][j] == 'Y') y++;
                    }
                }
                if (x == y && x > 0) total++;
            }
        }
        return total;
    }
};
