#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<char>> alternatingRings(int n, int m) {
        vector<vector<char>> grid(n, vector<char>(m));
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int ring = min(min(i, j), min(n - 1 - i, m - 1 - j));
                grid[i][j] = ring % 2 == 0 ? 'X' : '0';
            }
        }
        return grid;
    }
};
