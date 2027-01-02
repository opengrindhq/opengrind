#include <vector>
using namespace std;

class Solution {
    int n = 0, total = 0;
    long long rowsTried = 0;
    vector<vector<int>> grid;
    vector<bool> used;

    bool fits(int r, int c) {
        int row = 0, column = 0, falling = 0, rising = 0;
        for (int i = 0; i < n; i++) {
            row += grid[r][i];
            column += grid[i][c];
            falling += grid[i][i];
            rising += grid[i][n - 1 - i];
        }
        if (c == n - 1 && row != total) return false;
        if (r == n - 1) {
            if (column != total) return false;
            if (c == 0 && rising != total) return false;
            if (c == n - 1 && falling != total) return false;
        }
        return true;
    }

    bool place(int cell) {
        if (cell == n * n) return true;
        int r = cell / n, c = cell % n;
        for (int value = 1; value <= n * n; value++) {
            if (used[value]) continue;
            grid[r][c] = value;
            used[value] = true;
            if (fits(r, c)) {
                bool solved = place(cell + 1);
                if (cell == n - 1) rowsTried++;
                if (solved) return true;
            }
            used[value] = false;
            grid[r][c] = 0;
        }
        return false;
    }

public:
    vector<vector<int>> magicSquare(int n) {
        this->n = n;
        total = n * (n * n + 1) / 2;
        grid.assign(n, vector<int>(n, 0));
        used.assign(n * n + 1, false);
        rowsTried = 0;
        if (!place(0)) return {};
        return grid;
    }
};
