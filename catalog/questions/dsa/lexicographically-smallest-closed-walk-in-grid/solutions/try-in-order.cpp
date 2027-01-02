#include <string>
#include <vector>
using namespace std;

class Solution {
    int n, m, startRow, startCol;
    const int dr[4] = {1, 0, 0, -1};
    const int dc[4] = {0, -1, 1, 0};
    const char letters[4] = {'D', 'L', 'R', 'U'};
    string out;  // the letters of the walk being tried

    bool walk(const vector<vector<int>>& grid, int r, int c, int left) {
        if (left == 0) {
            bool home = r == startRow && c == startCol;
            return home;
        }
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && grid[nr][nc] == 0) {
                out.push_back(letters[d]);
                if (walk(grid, nr, nc, left - 1)) return true;
                out.pop_back();
            }
        }
        return false;  // every letter from here failed
    }

public:
    string smallestClosedWalk(vector<vector<int>>& grid, int startRow, int startCol, int k) {
        n = grid.size();
        m = grid[0].size();
        this->startRow = startRow;
        this->startCol = startCol;
        out.clear();
        walk(grid, startRow, startCol, k);
        return out;
    }
};
