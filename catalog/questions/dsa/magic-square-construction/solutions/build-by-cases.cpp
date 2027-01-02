#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    vector<vector<int>> siamese(int m) {
        vector<vector<int>> grid(m, vector<int>(m, 0));
        int r = 0, c = m / 2;
        for (int v = 1; v <= m * m; v++) {
            grid[r][c] = v;
            int nr = (r - 1 + m) % m, nc = (c + 1) % m;
            if (grid[nr][nc]) {
                nr = (r + 1) % m;
                nc = c;
            }
            r = nr;
            c = nc;
        }
        return grid;
    }

public:
    vector<vector<int>> magicSquare(int n) {
        if (n == 2) return {};
        vector<vector<int>> blocks = {{0, 2}, {3, 1}};
        if (n % 2 == 1) blocks = {{0}};
        int m = n / (int)blocks.size();
        vector<vector<int>> small;
        if (n % 4 != 0) small = siamese(m);
        vector<vector<int>> grid(n, vector<int>(n));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (n % 4 == 0) grid[i][j] = i * n + j + 1;
                else grid[i][j] = small[i % m][j % m] + blocks[i / m][j / m] * m * m;
            }
        }
        if (n % 4 == 0) {
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    if ((i % 4 == 0 || i % 4 == 3) == (j % 4 == 0 || j % 4 == 3))
                        grid[i][j] = n * n + 1 - grid[i][j];
                }
            }
            return grid;
        }
        if (n % 2 == 1) return grid;
        int k = (n - 2) / 4;
        for (int i = 0; i < m; i++) {
            int lo = (i == m / 2) ? 1 : 0;
            int hi = (i == m / 2) ? k : k - 1;
            for (int j = 0; j < n; j++) {
                if ((j >= lo && j <= hi) || j >= n - k + 1)
                    swap(grid[i][j], grid[i + m][j]);
            }
        }
        return grid;
    }
};
