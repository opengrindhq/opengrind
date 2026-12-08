#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> rotateTheBox(vector<vector<char>>& boxGrid) {
        int m = boxGrid.size(), n = boxGrid[0].size();
        vector<vector<char>> result(n, vector<char>(m, '.'));
        for (int r = 0; r < m; r++) {
            // The lowest spot the next stone in this row can reach.
            int freeSpot = n - 1;
            for (int c = n - 1; c >= 0; c--) {
                char cell = boxGrid[r][c];
                if (cell == '*') {
                    result[c][m - 1 - r] = '*';
                    freeSpot = c - 1;
                } else if (cell == '#') {
                    result[freeSpot][m - 1 - r] = '#';
                    freeSpot--;
                }
            }
        }
        return result;
    }
};
