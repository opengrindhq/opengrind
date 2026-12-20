#include <vector>
using namespace std;

class Solution {
public:
    vector<int> spiralOrder(vector<vector<int>>& matrix) {
        int rows = (int)matrix.size(), cols = (int)matrix[0].size();
        int cells = rows * cols;
        vector<vector<bool>> seen(rows, vector<bool>(cols, false));
        // Right, down, left, up: each turn moves to the next direction, clockwise.
        int dirs[4][2] = {{0, 1}, {1, 0}, {0, -1}, {-1, 0}};
        int r = 0, c = 0, d = 0;
        vector<int> out;
        for (int k = 0; k < cells; k++) {
            out.push_back(matrix[r][c]);
            seen[r][c] = true;
            int nr = r + dirs[d][0], nc = c + dirs[d][1];
            // Turn when the next cell is off the grid or already taken.
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || seen[nr][nc]) {
                d = (d + 1) % 4;
                nr = r + dirs[d][0];
                nc = c + dirs[d][1];
            }
            r = nr;
            c = nc;
        }
        return out;
    }
};
