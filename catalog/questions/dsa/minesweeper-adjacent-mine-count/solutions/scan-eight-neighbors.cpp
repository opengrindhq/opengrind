#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> adjacentMineCounts(vector<vector<char>>& grid) {
        int rows = grid.size(), cols = grid[0].size();
        vector<vector<char>> out(rows, vector<char>(cols, '0'));
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'x') {
                    out[r][c] = 'x';
                    continue;
                }
                int count = 0;
                for (int dr = -1; dr <= 1; dr++) {
                    for (int dc = -1; dc <= 1; dc++) {
                        int nr = r + dr, nc = c + dc;
                        if ((dr != 0 || dc != 0) && nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] == 'x') count++;
                    }
                }
                out[r][c] = char('0' + count);
            }
        }
        return out;
    }
};
